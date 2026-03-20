using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.ViewModels;
using System.Text.Json;

namespace ProjetPoolHockey.Services.IServices
{
	public class EquipeService : ServiceBaseAsync<Equipe>, IEquipeService
	{
		private readonly HttpClient httpClient;

		public EquipeService(ProjetPoolHockeyContext context, HttpClient _httpClient) : base(context)
		{
			httpClient = _httpClient;
		}

		public async Task<SeriesVM> GetSeriesAsync()
		{
			if (_context.Database.CanConnect())
			{
				SeriesVM serieVM = new SeriesVM();
				var series = await _context.SerieEquipes.Include(se => se.Serie).ThenInclude(s => s.Ronde)
														.Include(se => se.Equipe1)
														.Include(se => se.Equipe2).ToListAsync();

				// On filtre les series par ronde.
				List<SerieEquipes> seriesRonde1 = series.Where(se => se.Serie.Ronde.Numero == 1).ToList();
				List<SerieEquipes> seriesRonde2 = series.Where(se => se.Serie.Ronde.Numero == 2).ToList();
				List<SerieEquipes> seriesRonde3 = series.Where(se => se.Serie.Ronde.Numero == 3).ToList();
				List<SerieEquipes> serieFinale = series.Where(se => se.Serie.Ronde.Numero == 4).ToList();

				// On filtre les series par association.
				List<SerieEquipes> seriesRonde1Ouest = seriesRonde1.Where(se => se.Equipe1.Association == "Ouest").ToList();
				List<SerieEquipes> seriesRonde1Est = seriesRonde1.Where(se => se.Equipe1.Association == "Est").ToList();
				List<SerieEquipes> seriesRonde2Ouest = seriesRonde2.Where(se => se.Equipe1.Association == "Ouest").ToList();
				List<SerieEquipes> seriesRonde2Est = seriesRonde2.Where(se => se.Equipe1.Association == "Est").ToList();
				List<SerieEquipes> seriesRonde3Ouest = seriesRonde3.Where(se => se.Equipe1.Association == "Ouest").ToList();
				List<SerieEquipes> seriesRonde3Est = seriesRonde3.Where(se => se.Equipe1.Association == "Est").ToList();

				// On verifie si les donnees recuperees ne sont pas NULL pour chaque ronde.
				if (seriesRonde1Ouest.Count > 0 && seriesRonde1Est.Count > 0)
				{
					serieVM.AssOuest_SecCentrale_Serie1 = new SeriesVM.BracketSeriesVM(seriesRonde1Ouest[0]);
					serieVM.AssOuest_SecCentrale_Serie2 = new SeriesVM.BracketSeriesVM(seriesRonde1Ouest[1]);
					serieVM.AssOuest_SecPacifique_Serie1 = new SeriesVM.BracketSeriesVM(seriesRonde1Ouest[2]);
					serieVM.AssOuest_SecPacifique_Serie2 = new SeriesVM.BracketSeriesVM(seriesRonde1Ouest[3]);
					serieVM.AssEst_SecAtlantique_Serie1 = new SeriesVM.BracketSeriesVM(seriesRonde1Est[0]);
					serieVM.AssEst_SecAtlantique_Serie2 = new SeriesVM.BracketSeriesVM(seriesRonde1Est[1]);
					serieVM.AssEst_SecMetropolitaine_Serie1 = new SeriesVM.BracketSeriesVM(seriesRonde1Est[2]);
					serieVM.AssEst_SecMetropolitaine_Serie2 = new SeriesVM.BracketSeriesVM(seriesRonde1Est[3]);
				}
				if (seriesRonde2Ouest.Count > 0 && seriesRonde2Est.Count > 0)
				{
					serieVM.AssOuest_SecCentrale_Gagnants = new SeriesVM.BracketSeriesVM(seriesRonde2Ouest[0]);
					serieVM.AssOuest_SecPacifique_Gagnants = new SeriesVM.BracketSeriesVM(seriesRonde2Ouest[1]);
					serieVM.AssEst_SecAtlantique_Gagnants = new SeriesVM.BracketSeriesVM(seriesRonde2Est[0]);
					serieVM.AssEst_SecMetropolitaine_Gagnants = new SeriesVM.BracketSeriesVM(seriesRonde2Est[1]);
				}
				if (seriesRonde3Ouest.Count > 0 && seriesRonde3Est.Count > 0)
				{
					serieVM.SerieDemiFinaleOuest = new SeriesVM.BracketSeriesVM(seriesRonde3Ouest[0]);
					serieVM.SerieDemiFinalEst = new SeriesVM.BracketSeriesVM(seriesRonde3Est[0]);
				}
				if (serieFinale.Count > 0)
				{
					serieVM.BracketSerieFinal = new SeriesVM.BracketSeriesVM(serieFinale[0]);
				}
				// Renvoi le ViewModel(**SeriesVM**) avec tous les s�ries triees par ronde et association.
				return serieVM;
			}

			// Renvoi une reponse NULL si la BD n'est pas accessible.
			else
			{
				return null;
			}
		}


		public async Task<SelectList> GetEquipes(string association)
		{
			SelectList equipes = new SelectList(await _context.Equipes.Where(e => e.Association == association).OrderBy(e => e.Nom).ToListAsync(), "Id", "Nom");

			return equipes;
		}

		public async Task<bool> VerifierSeriesDejaChoisies()
		{
			return await _context.Series.Include(s => s.Ronde).AnyAsync(s => s.Ronde.Numero == 1);
		}

		public async Task<ChoixAffrontementsVM> GetEquipesChoisies()
		{
			List<Equipe> equipes = await _context.Equipes.Include(e => e.SerieEquipes).ToListAsync();
			List<SerieEquipes> seriesRonde1 = await _context.SerieEquipes.Include(se => se.Serie).ThenInclude(s => s.Ronde).Where(s => s.Serie.Ronde.Numero == 1).ToListAsync();

			ChoixAffrontementsVM choixAffrontementsVM = new ChoixAffrontementsVM();

			choixAffrontementsVM.AssOuest_SecCentrale_Serie1_Equipe1_Id = seriesRonde1[0].Equipe1Id;
			choixAffrontementsVM.AssOuest_SecCentrale_Serie1_Equipe2_Id = seriesRonde1[0].Equipe2Id;
			choixAffrontementsVM.AssOuest_SecCentrale_Serie2_Equipe1_Id = seriesRonde1[1].Equipe1Id;
			choixAffrontementsVM.AssOuest_SecCentrale_Serie2_Equipe2_Id = seriesRonde1[1].Equipe2Id;
			choixAffrontementsVM.AssOuest_SecPacifique_Serie1_Equipe1_Id = seriesRonde1[2].Equipe1Id;
			choixAffrontementsVM.AssOuest_SecPacifique_Serie1_Equipe2_Id = seriesRonde1[2].Equipe2Id;
			choixAffrontementsVM.AssOuest_SecPacifique_Serie2_Equipe1_Id = seriesRonde1[3].Equipe1Id;
			choixAffrontementsVM.AssOuest_SecPacifique_Serie2_Equipe2_Id = seriesRonde1[3].Equipe2Id;
			choixAffrontementsVM.AssEst_SecAtlantique_Serie1_Equipe1_Id = seriesRonde1[4].Equipe1Id;
			choixAffrontementsVM.AssEst_SecAtlantique_Serie1_Equipe2_Id = seriesRonde1[4].Equipe2Id;
			choixAffrontementsVM.AssEst_SecAtlantique_Serie2_Equipe1_Id = seriesRonde1[5].Equipe1Id;
			choixAffrontementsVM.AssEst_SecAtlantique_Serie2_Equipe2_Id = seriesRonde1[5].Equipe2Id;
			choixAffrontementsVM.AssEst_SecMetropolitaine_Serie1_Equipe1_Id = seriesRonde1[6].Equipe1Id;
			choixAffrontementsVM.AssEst_SecMetropolitaine_Serie1_Equipe2_Id = seriesRonde1[6].Equipe2Id;
			choixAffrontementsVM.AssEst_SecMetropolitaine_Serie2_Equipe1_Id = seriesRonde1[7].Equipe1Id;
			choixAffrontementsVM.AssEst_SecMetropolitaine_Serie2_Equipe2_Id = seriesRonde1[7].Equipe2Id;

			return choixAffrontementsVM;
		}


		public async Task EnregistrerSeries1ereRonde(ChoixAffrontementsVM choixAffrontementsVM)
		{
			if (!await _context.Series.Include(s => s.Ronde).AnyAsync(s => s.Ronde.Numero == 1))
			{
				var saison = await _context.Saisons.Where(s => s.Statut == Utility.Statut.EnCours).FirstOrDefaultAsync();

				var nouvelleRonde = await _context.Rondes.FirstOrDefaultAsync(r => r.Statut == Utility.Statut.EnCours);

				List<Equipe> equipes = await _context.Equipes.ToListAsync();

				List<Equipe> equipesChoisies = new List<Equipe>();

				// Apres avoir recupere la liste des equipes, on filtre les equipes afin de les jumeler dans une serie.
				Equipe equipe1 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecCentrale_Serie1_Equipe1_Id).Single();
				Equipe equipe2 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecCentrale_Serie1_Equipe2_Id).Single();
				Equipe equipe3 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecCentrale_Serie2_Equipe1_Id).Single();
				Equipe equipe4 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecCentrale_Serie2_Equipe2_Id).Single();
				Equipe equipe5 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecPacifique_Serie1_Equipe1_Id).Single();
				Equipe equipe6 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecPacifique_Serie1_Equipe2_Id).Single();
				Equipe equipe7 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecPacifique_Serie2_Equipe1_Id).Single();
				Equipe equipe8 = equipes.Where(e => e.Id == choixAffrontementsVM.AssOuest_SecPacifique_Serie2_Equipe2_Id).Single();
				Equipe equipe9 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecAtlantique_Serie1_Equipe1_Id).Single();
				Equipe equipe10 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecAtlantique_Serie1_Equipe2_Id).Single();
				Equipe equipe11 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecAtlantique_Serie2_Equipe1_Id).Single();
				Equipe equipe12 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecAtlantique_Serie2_Equipe2_Id).Single();
				Equipe equipe13 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecMetropolitaine_Serie1_Equipe1_Id).Single();
				Equipe equipe14 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecMetropolitaine_Serie1_Equipe2_Id).Single();
				Equipe equipe15 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecMetropolitaine_Serie2_Equipe1_Id).Single();
				Equipe equipe16 = equipes.Where(e => e.Id == choixAffrontementsVM.AssEst_SecMetropolitaine_Serie2_Equipe2_Id).Single();

				// Pour chaque pair de 2 equipes, une nouvelle serie est creee.
				// !!IMPORTANT!! -- L'ordre des equipes ne doit pas etre modifier. 
				Serie serie1 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie2 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie3 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie4 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie5 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie6 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie7 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };
				Serie serie8 = new Serie { Ronde = nouvelleRonde, Statut = Utility.Statut.EnCours };

				SerieEquipes serieEquipes1 = new SerieEquipes { Equipe1 = equipe1, Equipe2 = equipe2, Serie = serie1 };
				SerieEquipes serieEquipes2 = new SerieEquipes { Equipe1 = equipe3, Equipe2 = equipe4, Serie = serie2 };
				SerieEquipes serieEquipes3 = new SerieEquipes { Equipe1 = equipe5, Equipe2 = equipe6, Serie = serie3 };
				SerieEquipes serieEquipes4 = new SerieEquipes { Equipe1 = equipe7, Equipe2 = equipe8, Serie = serie4 };
				SerieEquipes serieEquipes5 = new SerieEquipes { Equipe1 = equipe9, Equipe2 = equipe10, Serie = serie5 };
				SerieEquipes serieEquipes6 = new SerieEquipes { Equipe1 = equipe11, Equipe2 = equipe12, Serie = serie6 };
				SerieEquipes serieEquipes7 = new SerieEquipes { Equipe1 = equipe13, Equipe2 = equipe14, Serie = serie7 };
				SerieEquipes serieEquipes8 = new SerieEquipes { Equipe1 = equipe15, Equipe2 = equipe16, Serie = serie8 };

				await _context.AddRangeAsync(serie1, serie2, serie3, serie4, serie5, serie6, serie7, serie8);
				await _context.AddRangeAsync(serieEquipes1, serieEquipes2, serieEquipes3, serieEquipes4, serieEquipes5, serieEquipes6, serieEquipes7, serieEquipes8);
			}
			else
			{
				var series = await _context.SerieEquipes.Include(se => se.Serie).ThenInclude(s => s.Ronde).Where(se => se.Serie.Ronde.Numero == 1).ToListAsync();

				series[0].Equipe1Id = choixAffrontementsVM.AssOuest_SecCentrale_Serie1_Equipe1_Id;
				series[0].Equipe2Id = choixAffrontementsVM.AssOuest_SecCentrale_Serie1_Equipe2_Id;
				series[1].Equipe1Id = choixAffrontementsVM.AssOuest_SecCentrale_Serie2_Equipe1_Id;
				series[1].Equipe2Id = choixAffrontementsVM.AssOuest_SecCentrale_Serie2_Equipe2_Id;
				series[2].Equipe1Id = choixAffrontementsVM.AssOuest_SecPacifique_Serie1_Equipe1_Id;
				series[2].Equipe2Id = choixAffrontementsVM.AssOuest_SecPacifique_Serie1_Equipe2_Id;
				series[3].Equipe1Id = choixAffrontementsVM.AssOuest_SecPacifique_Serie2_Equipe1_Id;
				series[3].Equipe2Id = choixAffrontementsVM.AssOuest_SecPacifique_Serie2_Equipe2_Id;
				series[4].Equipe1Id = choixAffrontementsVM.AssEst_SecAtlantique_Serie1_Equipe1_Id;
				series[4].Equipe2Id = choixAffrontementsVM.AssEst_SecAtlantique_Serie1_Equipe2_Id;
				series[5].Equipe1Id = choixAffrontementsVM.AssEst_SecAtlantique_Serie2_Equipe1_Id;
				series[5].Equipe2Id = choixAffrontementsVM.AssEst_SecAtlantique_Serie2_Equipe2_Id;
				series[6].Equipe1Id = choixAffrontementsVM.AssEst_SecMetropolitaine_Serie1_Equipe1_Id;
				series[6].Equipe2Id = choixAffrontementsVM.AssEst_SecMetropolitaine_Serie1_Equipe2_Id;
				series[7].Equipe1Id = choixAffrontementsVM.AssEst_SecMetropolitaine_Serie2_Equipe1_Id;
				series[7].Equipe2Id = choixAffrontementsVM.AssEst_SecMetropolitaine_Serie2_Equipe2_Id;

				foreach (var serie in series)
				{
					_context.Update(serie);
				}
			}
			await _context.SaveChangesAsync();
		}


		[HttpGet]
		public async Task<List<string>> GetTricodeFullName()
		{
			string apiUrl = "https://api.nhle.com/stats/rest/en/team";

			try
			{
				var request = await httpClient.GetAsync(apiUrl);
				request.EnsureSuccessStatusCode();
				var data = await request.Content.ReadAsStringAsync();


				using (JsonDocument json = JsonDocument.Parse(data))
				{
					var root = json.RootElement;

					var equipes = root.GetProperty("data");

					var Liste = new List<string>();

					foreach (var equipe in equipes.EnumerateArray())
					{
						var fullName = equipe.GetProperty("fullName").GetString();
						var triCode = equipe.GetProperty("triCode").GetString();

						Liste.Add(fullName + ", " + triCode + " ;");
					}

					return Liste;
				}
			}
			catch (Exception e)
			{
				return null;
			}

		}

		public async Task<List<SerieEquipes>> ListScoreSerieAsync()
		{
			return await _context.SerieEquipes.ToListAsync();
		}

		public void UpdateRonde(RondesVM ronde)
		{
			if (ronde.ronde1 != null)
			{
				UpdateSerieEquipe(ronde.ronde1);
			}

			if (ronde.ronde2 != null)
			{
				UpdateSerieEquipe(ronde.ronde2);
			}

			if (ronde.ronde3 != null)
			{
				UpdateSerieEquipe(ronde.ronde3);
			}

			if (ronde.ronde4 != null)
			{
				UpdateSerieEquipe(ronde.ronde4);
			}
			_context.SaveChanges();
		}

		private void UpdateSerieEquipe(List<SerieEquipes> serieEquipes)
		{
			foreach (var serie in serieEquipes)
			{
				SerieEquipes serieEquipe = _context.SerieEquipes.Where(se => se.Equipe1Id == serie.Equipe1Id && se.Equipe2Id == serie.Equipe2Id).SingleOrDefault();
				serieEquipe.Equipe1_Score = serie.Equipe1_Score;
				serieEquipe.Equipe2_Score = serie.Equipe2_Score;

				UpdateSerie(serieEquipe, serie.SerieId);

				_context.SerieEquipes.Update(serieEquipe);
			}
		}

		private void UpdateSerie(SerieEquipes serieEquipe, int serieID)
		{
			Serie serieContext = _context.Series.Where(s => s.Id == serieID).SingleOrDefault();
			if (serieEquipe.Equipe1_Score != 4 && serieEquipe.Equipe2_Score != 4)
			{
				serieContext.GagnantId = null;
				serieContext.Statut = Utility.Statut.EnCours;
			}
			if (serieEquipe.Equipe1_Score == 4)
			{
				serieContext.GagnantId = serieEquipe.Equipe1Id;
				serieContext.Statut = Utility.Statut.Fini;
			}
			if (serieEquipe.Equipe2_Score == 4)
			{
				serieContext.GagnantId = serieEquipe.Equipe2Id;
				serieContext.Statut = Utility.Statut.Fini;
			}

			_context.Series.Update(serieContext);
		}

		public async Task<List<SerieEquipes>> GetRoundAsync(int nbrAvant, int nbrRecupere)
		{
			return await _context.SerieEquipes.Include(se => se.Serie)
												.Include(se => se.Equipe1)
												.Include(se => se.Equipe2)
												.Skip(nbrAvant)
												.Take(nbrRecupere).ToListAsync();
		}

		public async Task<RondesVM> RemplireRound()
		{
			RondesVM ronde = new RondesVM();
			ronde.ronde1 = await GetRoundAsync(0, 8);
			ronde.ronde2 = await GetRoundAsync(8, 4);
			ronde.ronde3 = await GetRoundAsync(12, 2);
			ronde.ronde4 = await GetRoundAsync(14, 1);
			return ronde;
		}
	}
}
