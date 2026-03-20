using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;
using ProjetPoolHockey.ViewModels;

namespace ProjetPoolHockey.Controllers
{
    public class EquipeController : Controller
    {
        private readonly IEquipeService _serviceEquipe;
        private readonly IRondeService _rondeService;
        private readonly HttpClient _httpClient;

        public EquipeController(IEquipeService serviceEquipe, HttpClient httpClient, ProjetPoolHockeyContext context, IRondeService rondeService)
        {
            _serviceEquipe = serviceEquipe;
            _rondeService = rondeService;
            _httpClient = httpClient;
        }

        public async Task<IActionResult> GestionSeries()
        {
            RondesVM ronde = new RondesVM();
            ronde = await _serviceEquipe.RemplireRound();
            return View(ronde);
        }

        [HttpPost]
        public async Task<IActionResult> GestionSeries(RondesVM rondes)
        {
            if (rondes.ronde1 != null)
            {
                _serviceEquipe.UpdateRonde(rondes);
                rondes = await _serviceEquipe.RemplireRound();
                TempData[AppConstants.Success] = "Les données ont été enregistré.";
                return View(rondes);
            }
            return View(rondes);
        }

        public async Task<IActionResult> SchemaSeries()
        {
            SeriesVM seriesVM = await _serviceEquipe.GetSeriesAsync();
            if (seriesVM != null)
            {
                return View(seriesVM);
            }
            else
            {
                TempData[AppConstants.Error] = "Erreur de connexion à la BD. Réesayer plus tard.";
                return RedirectToAction("Index", "Home");
            }
        }


        public async Task<IActionResult> ChoixAffrontement()
        {
            try
            {
                SelectList listeEquipesOuest = await _serviceEquipe.GetEquipes("Ouest");
                SelectList listeEquipesEst = await _serviceEquipe.GetEquipes("Est");

                ViewBag.ListeEquipesOuest = listeEquipesOuest;
                ViewBag.ListeEquipesEst = listeEquipesEst;

                Ronde ronde = await _rondeService.GetRondeEnCours();

                if(ronde == null)
                {
                    TempData[AppConstants.Error] = "La ronde n'est pas en cours!";
                    return RedirectToAction("Index", "Ronde");
                }
                if (ronde != null && await _serviceEquipe.VerifierSeriesDejaChoisies())
                {
                    ViewBag.NroRonde = ronde.Numero;
                    var equipesChoisies = await _serviceEquipe.GetEquipesChoisies();
                    return View(equipesChoisies);
                }
                else
                {
                    ViewBag.NroRonde = ronde.Numero;
                    return View(new ChoixAffrontementsVM());
                }                
            }
            catch (Exception exception)
            {
                TempData[AppConstants.Error] = "Erreur de connexion à la BD. Réessayer plus tard.";
                return RedirectToAction("Index", "Home");
            }
        }


        [HttpPost]
        public async Task<IActionResult> ChoixAffrontement(ChoixAffrontementsVM choixAffrontementsVM)
        {

            if (ModelState.IsValid)
            {
                await _serviceEquipe.EnregistrerSeries1ereRonde(choixAffrontementsVM);
                TempData[AppConstants.Success] = $"Vos choix pour les affrontements ont bien été enregistrés";
                return RedirectToAction("SchemaSeries", "Equipe");
            }

            SelectList listeEquipesOuest = await _serviceEquipe.GetEquipes("Ouest");
            SelectList listeEquipesEst = await _serviceEquipe.GetEquipes("Est");

            ViewBag.ListeEquipesOuest = listeEquipesOuest;
            ViewBag.ListeEquipesEst = listeEquipesEst;

            Ronde ronde = await _rondeService.GetRondeEnCours();
            ViewBag.NroRonde = ronde.Numero;

            return View(choixAffrontementsVM);

        }

        public async Task<IActionResult> ListEquipes()
        {
            List<string> listeEquipes = await _serviceEquipe.GetTricodeFullName();

            return View(listeEquipes);
        }
    }
}
