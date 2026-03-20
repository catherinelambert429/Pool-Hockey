using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.ViewModels;

using ProjetPoolHockey.Utility;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using NuGet.Packaging.Signing;
using Microsoft.AspNetCore.Identity;

namespace ProjetPoolHockey.Services
{
    public class ParticipantService : ServiceBaseAsync<Participant>, IParticipantService
    {
        private readonly UserManager<Participant> _userManager;
        private readonly HttpClient _httpClient;
       

        public ParticipantService(ProjetPoolHockeyContext context, UserManager<Participant> userManager, HttpClient httpClient) : base(context) 
        {
             _userManager = userManager; 
            _httpClient= httpClient;
        }


        public async Task<List<ScoreParticipantsVM>> GetScoreParticipantsVM()
        {
            var listeVM = new List<ScoreParticipantsVM>();

            var participants = await  _context.Participants.Where(p => p.Pseudo != "admin")
                                                           .Include(p => p.Predictions)
                                                           .ThenInclude(pr => pr.Choix).ToListAsync();
            foreach(var participant in participants)
            {
                listeVM.Add(new ScoreParticipantsVM()
                {
                    Pseudo = participant.Pseudo,
                    Pointage = participant.Predictions.Where(pr => pr.Choix.EstBon == true).Sum(pr => pr.Choix.Point)
                });
            }

            return listeVM.OrderByDescending(p => p.Pointage).ToList();
        }


        public async Task<List<ClassementVM>> GetListClassementVM()
        {
            var listeClassementVM = new List<ClassementVM>();
            var series = await _context.Series.Include(s => s.Ronde).Include(s => s.SerieEquipes).ToListAsync();
            var participants = await _context.Participants.Include(p => p.Predictions).ThenInclude(p => p.Choix).ToListAsync();

            if (participants != null && series != null)
            {
                foreach (var participant in participants)
                {
                    if (!await _userManager.IsInRoleAsync(await _userManager.FindByIdAsync(participant.Id.ToString()), "admin"))
                    {
                        var classementVM = new ClassementVM
                        {
                            PseudoParticipant = participant.Pseudo
                        };

                        for (int numeroRonde = 1; numeroRonde <= 4; numeroRonde++)
                        {
                            classementVM = CalculPointage.CalculerResultatsRonde(classementVM, participant, series, numeroRonde);
                        }

                        classementVM = CalculPointage.CalculerPoints(classementVM, participant);

                        ColorerLesPredictionsRougesVerts(participant, series, classementVM);

                        listeClassementVM.Add(classementVM);
                    }
                }
            }
            listeClassementVM = listeClassementVM.OrderByDescending(vm => vm.PointsAccumulesTotal).ToList();

            return listeClassementVM;
        }


        public async Task<PredictionVM> GetPredictionViewModelAsync(int participantId, bool isEditable)
        {
            if (participantId == 0)
            {
                throw new Exception("Veuillez choisir un participant !");
            }

            // Récupération du participant
            var participant = await _context.Participants.FindAsync(participantId);
            if (participant == null)
            {
                throw new Exception("Le participant n'existe pas !");
            }

            // Chargement des séries/matchs avec leurs équipes
            var serieEquipes = await _context.SerieEquipes
                .Include(se => se.Serie)
                .Include(se => se.Equipe1)
                .Include(se => se.Equipe2)
                .ToListAsync();
            // Charger les prédictions déjà enregistrées pour ce participant
            var participantPredictions = _context.Predictions
                .Where(p => p.ParticipantId == participantId)
                .Include(p => p.Choix)
                .ToList();

            // Vérifier si les séries existent
            if (!serieEquipes.Any())
            {
                throw new Exception("Les séries n'existent pas encore !");
            }

            // numéro ronde

            if (_context.Rondes.All(r => r.Statut == Statut.Fini))
            {
                throw new Exception($"Toutes les rondes sont terminées !! ");
            }

            try
            {
                var uneVariable=_context.Rondes.Where(r => r.Statut == Statut.EnCours).SingleOrDefaultAsync().Result!.Numero;
            }
            catch (Exception ex)
            {
                throw new Exception($"La ronde est en cours");
            }

            var RondeNumber = _context.Rondes.Where(r => r.Statut == Statut.EnCours).SingleOrDefaultAsync().Result!.Numero;

            if (RondeNumber==2) // 8(av) et 4 apres  == 12
            {
                if (participantPredictions.Count()<=0)
                {
                    throw new Exception($"Absence de prédiction pour ce participant pour la ronde {RondeNumber-1}.");
                }
                
            }

            if (RondeNumber == 3) // 12(av) et 2 apres  == 14
            {
                if (participantPredictions.Count() <= 8)
                {
                    throw new Exception($"Absence de prédiction pour ce participant pour la ronde {RondeNumber - 1}.");
                }

            }

            if (RondeNumber == 4) // 14(av) et 1 apres  == 15
            {
                if (participantPredictions.Count() <= 12)
                {
                    throw new Exception($"Absence de prédiction pour ce participant pour la ronde {RondeNumber - 1}.");
                }

            }

            // Créer les choix de prédiction
            var predictionsList = new List<PredictionChoice>();
            foreach (var se in serieEquipes)
            {
                var predictionEntity = participantPredictions.FirstOrDefault(p => p.SerieId == se.SerieId);
                if (predictionEntity != null && predictionEntity.Choix != null)
                {
                    var choix = predictionEntity.Choix;
                    predictionsList.Add(new PredictionChoice
                    {
                        SerieId = se.SerieId,
                        PredictedWinnerId = choix.EquipeId,
                        PredictionValue = choix.Point,
                        StatutSerie= (int)se.Serie.Statut,
                        RondeNumber= RondeNumber
                    });
                }
                else
                {
                    predictionsList.Add(new PredictionChoice
                    {
                        SerieId = se.SerieId,
                        StatutSerie = (int)se.Serie.Statut,
                        RondeNumber = RondeNumber
                    });
                }
            }

            
            // Construire le view model
            var viewModel = new PredictionVM
            {
                ParticipantId = participant.Id,
                SerieEquipes = serieEquipes,
                Predictions = predictionsList,
                IsEditable = isEditable // mode édition ou consultation
            };

            return viewModel;
        }

        [HttpGet]
        public async Task<PartiesGagnantesVM> ObtenirResultatsPartiesAsync()
        {
            List<Equipe> equipe = await _context.Equipes.ToListAsync();

            var series = await _context.Series.Include(s => s.SerieEquipes)
                                              .ThenInclude(e => e.Equipe1).Include(s => s.SerieEquipes)
                                              .ThenInclude(e => e.Equipe2).ToListAsync();

            //Pour année passée:
            string url = "https://api-web.nhle.com/v1/playoff-series/carousel/20222023";

            //Pour année en cours:
            //string url = "https://api-web.nhle.com/v1/playoff-series/carousel/20242025";

            try
            {
                HttpResponseMessage request = await _httpClient.GetAsync(url);
                request.EnsureSuccessStatusCode();
                var answer = await request.Content.ReadAsStringAsync();

                PartiesGagnantesVM rondes = JsonSerializer.Deserialize<PartiesGagnantesVM>(answer, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                foreach (Round round in rondes.Rounds)
                {

                    foreach (var serie in round.Series)
                    {
                        Team TeamBS = serie.BottomSeed;
                        Team TeamTS = serie.TopSeed;

                        int winningId = serie.WinningTeamId;

                        Equipe? equipeGagnante = new Equipe();

                        if (TeamBS.Id == winningId)
                        {
                            equipeGagnante = equipe.FirstOrDefault(e => e.AbreviationNom == TeamBS.Abbrev);


                        }
                        else if (TeamTS.Id == winningId)
                        {
                            equipeGagnante = equipe.FirstOrDefault(e => e.AbreviationNom == TeamTS.Abbrev);
                        }
                        if (equipeGagnante != null)
                        {

                            Serie serieBD = series.Where(s => s.SerieEquipes.Select(se => se.Equipe1Id).Single() == equipeGagnante.Id
                                                         || s.SerieEquipes.Select(se => se.Equipe2Id).Single() == equipeGagnante.Id).Single();

                            serieBD.GagnantId = equipeGagnante.Id;
                        }
                    }
                }

                return rondes;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de l'appel à l'API");
            }

        }

        public async Task<string> ProcessPredictionsAsync(PredictionVM model)
        {
            // Vérification côté serveur : chaque case doit être unique
            if (model.Predictions.GroupBy(p => p.PredictionValue).Any(g => g.Count() > 1))
            {
                return "Chaque case doit être unique.";
            }

            //// Vérification côté serveur : chaque équipe ne doit être sélectionnée qu'une seule fois
            //if (model.Predictions.GroupBy(p => p.PredictedWinnerId).Any(g => g.Count() > 1))
            //{
            //    return "Chaque équipe ne peut être sélectionnée qu'une seule fois.";
            //}

            // Parcours de chaque choix de prédiction
            foreach (var predictionChoice in model.Predictions)
            {
                // Recherche d'une prédiction existante pour ce participant et cette série
                var existingPrediction = await _context.Predictions
                    .Include(p => p.Choix)
                    .FirstOrDefaultAsync(p => p.ParticipantId == model.ParticipantId && p.SerieId == predictionChoice.SerieId);

                var equipeChoisie = await _context.Equipes.FindAsync(predictionChoice.PredictedWinnerId);

                if (existingPrediction != null)
                {
                    // La prédiction existe déjà : mettre à jour le choix associé
                    if (existingPrediction.Choix != null && existingPrediction.Choix != null)
                    {
                        var choix = existingPrediction.Choix;
                        choix.Point = predictionChoice.PredictionValue;
                        choix.EquipeId = predictionChoice.PredictedWinnerId;

                        _context.Choix.Update(choix);
                    }
                    else
                    {
                        // Aucune entité Choix n'est associée : on en crée une nouvelle
                        var newChoix = new Choix
                        {
                            Point = predictionChoice.PredictionValue,
                            EquipeId = predictionChoice.PredictedWinnerId,
                            PredictionId = existingPrediction.Id,
                            Logo = equipeChoisie.Logo
                        };
                        _context.Choix.Add(newChoix);
                    }
                }
                else
                {
                    // Aucune prédiction existante : on la crée
                    var newPrediction = new Prediction
                    {
                        ParticipantId = model.ParticipantId,
                        SerieId = predictionChoice.SerieId
                    };
                    _context.Predictions.Add(newPrediction);
                    await _context.SaveChangesAsync();

                    // Création du Choix associé à la nouvelle prédiction
                    var newChoix = new Choix
                    {
                        Point = predictionChoice.PredictionValue,
                        EquipeId = predictionChoice.PredictedWinnerId,
                        PredictionId = newPrediction.Id,
                        Logo = equipeChoisie.Logo
                    };
                    _context.Choix.Add(newChoix);
                }
            }

            await _context.SaveChangesAsync();
            return "Prédictions enregistrées avec succès !";
        }

        public List<Groupe> TrouverTousLesGroupes()
        {
            return _context.Groupes.ToList();
        }

        //n'est pas utilisé suite a une fusion, est-ce normal?
        public async Task<Participant> TrouverPremierParticipantAsync(int id)
        {
            return await _context.Participants.Include(p => p.Groupes).FirstOrDefaultAsync(p => p.Id == id);
        }

        public ClassementVM ColorerLesPredictionsRougesVerts(Participant participant, List<Serie> series, ClassementVM classementVM)
        {

            foreach (var Prediction in participant.Predictions)
            {
                int equipeChoisie = Prediction.Choix.EquipeId;
                int rondeDuChoix = Prediction.Serie.Ronde.Numero;
                int scoreEquipeChoisie = 0;
                int scoreAutreEquipe = 0;

                // Récupérer le match correspondant à la ronde et à l'équipe choisie
                var match = Prediction.Serie.SerieEquipes
                                                        .FirstOrDefault(se => se.Serie.Ronde.Numero == rondeDuChoix &&
                                                        (se.Equipe1Id == equipeChoisie || se.Equipe2Id == equipeChoisie));

                // Si un match est trouvé
                if (match != null)
                {
                    if (match.Equipe1Id == equipeChoisie)
                    {
                        scoreEquipeChoisie = match.Equipe1_Score;
                        scoreAutreEquipe = match.Equipe2_Score;
                    }
                    else
                    {
                        scoreEquipeChoisie = match.Equipe2_Score;
                        scoreAutreEquipe = match.Equipe1_Score;
                    }
                }

                classementVM.ListeChoixVM.Add(new ClassementVM.ChoixVM
                {
                    choix = Prediction.Choix,
                    EnTrainDePerdre = scoreEquipeChoisie < scoreAutreEquipe,
                    statutSerie = Prediction.Serie.Statut
                });
            }

            return classementVM;
        }

        
    }

}
