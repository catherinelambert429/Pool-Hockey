using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;
using ProjetPoolHockey.ViewModels;
using System.Net.Http;
using System.Text.Json;




namespace ProjetPoolHockey.Controllers
{
    public class ParticipantController : Controller
    {
        private readonly IParticipantService _serviceParticipant;
        private readonly IRondeService _rondeService;
        private readonly UserManager<Participant> _userManager;
        private readonly HttpClient _httpClient;

        public ParticipantController(IParticipantService serviceParticipant, UserManager<Participant> userManager, IRondeService rondeService, HttpClient httpClient)
        {
            _serviceParticipant = serviceParticipant;
            _httpClient = httpClient;
            _userManager = userManager;
            _rondeService = rondeService;
        }
        

        public async Task<IActionResult> Index()
        {
            IEnumerable<Participant> participants = await _serviceParticipant.GetAllAsync();
            return View(participants);
        }


        public async Task<IActionResult> Edit(int id)
        {
            Participant? participant = await _userManager.FindByIdAsync(id.ToString());
            return View(participant);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Participant participant, string? MotDePasseActuel, string? NouveauMotPasse)
        {
            ModelState.Remove("MotPasse");
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(participant.Id.ToString());

                if (user != null)
                {
                    user.Pseudo = participant.Pseudo;
                    user.Nom = participant.Nom;
                    user.Prenom = participant.Prenom;
                    user.Cellulaire = participant.Cellulaire;
                    user.Courriel = participant.Courriel;
                    user.Email = participant.Courriel;
                    user.EstAvise = participant.EstAvise;

                    if (NouveauMotPasse != null)
                    {
                        var validPassword = await _userManager.ChangePasswordAsync(user, MotDePasseActuel, NouveauMotPasse);

                        if (validPassword.Succeeded)
                        {
                            user.MotPasse = NouveauMotPasse;
                            var update = await _userManager.UpdateAsync(user);
                            if (update.Succeeded)
                            {
                                TempData[AppConstants.Success] = $"Les modifications pour {participant.Pseudo} ont bien été effectuées";
                                return this.RedirectToAction("Index");
                            }
                            foreach (var error in update.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                            foreach (var error in validPassword.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                        }
                    }
                    else
                    {
                        var update = await _userManager.UpdateAsync(user);
                        if (update.Succeeded)
                        {
                            TempData[AppConstants.Success] = $"Les modifications pour {participant.Pseudo} ont bien été effectuées";
                            return this.RedirectToAction("Index");
                        }
                        foreach (var error in update.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }                                     
                }
            }
            return View(participant);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Participant participant)
        {
            if (ModelState.IsValid)
            {
                var newUser = new Participant
                {
                    UserName = participant.Pseudo,
                    Pseudo = participant.Pseudo,
                    Nom = participant.Nom,
                    Prenom = participant.Prenom,
                    MotPasse = participant.MotPasse,
                    Courriel = participant.Courriel,
                    Email = participant.Courriel,
                    EstAvise = participant.EstAvise
                };

                var result = await _userManager.CreateAsync(newUser, participant.MotPasse);

                if (ModelState.ErrorCount > 0 || result.Errors.Count() > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                        return View(participant);
                    }
                }

                if (result.Succeeded)
                {
                    if (participant.EstAdmin == true) { await _userManager.AddToRoleAsync(newUser, "admin"); }
                    else { await _userManager.AddToRoleAsync(newUser, "participant"); }
                    TempData[AppConstants.Success] = $"Participant, {newUser.Prenom}, ajouté au pool.";
                    return RedirectToAction("Index", "Participant");
                }
            }
            return View(participant);
        }


        public async Task<IActionResult> Classement()
        {
            var listeClassementVM = await _serviceParticipant.GetListClassementVM();

            return View(listeClassementVM);
        }


        public async Task<IActionResult> Delete(int id)
        {
            Participant? participant = await _userManager.FindByIdAsync(id.ToString());
            if(participant == null)
            {
                return NotFound();
            }
            return View(participant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            Participant? participant = await _serviceParticipant.GetByIdAsync(id);
            if (participant == null)
            {
                return NotFound();
            }
            await _serviceParticipant.DeleteAsync(id);
            TempData[AppConstants.Success] = $"{participant.Nom} participant a été supprimé";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Prediction(int id, bool isEditable = true)
        {
            try
            {
                var viewModel = await _serviceParticipant.GetPredictionViewModelAsync(id, isEditable);
                
                ViewBag.NumeroRondeEnCours = _rondeService.GetRondeEnCours().Result.Numero;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData[AppConstants.Error] = ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Prediction(PredictionVM model)
        {
            var result = await _serviceParticipant.ProcessPredictionsAsync(model);

            if (result.Contains("Chaque case doit être unique.") || result.Contains("Chaque équipe ne peut être sélectionnée qu'une seule fois."))
            {
                ModelState.AddModelError("", result);
                return View(model);
            }

            TempData[AppConstants.Success] = result;
            return RedirectToAction("Classement", "Participant");
        }
        [HttpGet]
        public async Task<IActionResult> ObtenirResultatsPartiesAsync()
        {
            try
            {
                PartiesGagnantesVM result = await _serviceParticipant.ObtenirResultatsPartiesAsync();
                return Ok(result);
            }

            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de l'appel API");

            }

        }

    }
}
