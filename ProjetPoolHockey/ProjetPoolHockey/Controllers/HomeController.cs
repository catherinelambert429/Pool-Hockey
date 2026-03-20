using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;
using ProjetPoolHockey.ViewModels;
using System.Security.Claims;

namespace ProjetPoolHockey.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IParticipantService _serviceParticipant;
        private readonly UserManager<Participant> _userManager;
        private readonly SignInManager<Participant> _signInManager;

        public HomeController(ILogger<HomeController> logger, IParticipantService serviceParticipant, UserManager<Participant> userManager, SignInManager<Participant> signInManager)
        {
            _logger = logger;
            _serviceParticipant = serviceParticipant;
            _userManager = userManager;
            _signInManager = signInManager;
        }


        public async Task<IActionResult> Index()
        {
            List<ScoreParticipantsVM> listeVM = await _serviceParticipant.GetScoreParticipantsVM();

            return View(listeVM);
        }


        public IActionResult Inscription()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscription(InscriptionVM inscriptionVM)
        {
            if (ModelState.IsValid)
            {
                Participant newUser = new Participant { 
                    UserName = inscriptionVM.Pseudo,
                    Pseudo = inscriptionVM.Pseudo,
                    Nom = inscriptionVM.Nom,
                    Prenom = inscriptionVM.Prenom,
                    MotPasse = inscriptionVM.MotPasse,
                    Courriel = inscriptionVM.Courriel,
                    Email = inscriptionVM.Courriel,
                    EstAvise = inscriptionVM.EstAvise
                };                

                IdentityResult result = await _userManager.CreateAsync(newUser, inscriptionVM.MotPasse);

                if (inscriptionVM.MotPasse != inscriptionVM.MotPasseConfirmation)
                {
                    ModelState.AddModelError("MotPasseConfirmation", "Les mots de passe ne correspondent pas.");
                    if (result.Succeeded) { await _userManager.DeleteAsync(newUser); }
                }

                if (ModelState.ErrorCount > 0 || result.Errors.Count() > 0)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);                        
                    }
                    return View(inscriptionVM);
                }

                if (ModelState.IsValid && result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(newUser, "participant");
                    TempData[AppConstants.Success] = $"Bienvenue dans le pool, {newUser.Prenom}";
                    return RedirectToAction("Index", "Home");
                }                
            }
            return View(inscriptionVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Connexion(ConnexionVM  connexionVM)
        {
            if (ModelState.IsValid)
            {
                Participant user = await _userManager.Users.FirstOrDefaultAsync(u => u.Pseudo == connexionVM.Identifiant);

                if(user == null)
                {
                    user = await _userManager.Users.FirstOrDefaultAsync(u => u.Courriel == connexionVM.Identifiant);
                }

                if (user != null && await _userManager.CheckPasswordAsync(user, connexionVM.MotDePasse))
                {
                    try
                    {
                        List<Claim> sessionClaims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Pseudo),
                            new Claim(ClaimTypes.Email, user.Email),
                            new Claim(ClaimTypes.Role, (await _userManager.IsInRoleAsync(user,"admin") ? "admin" : "participant")),
                            new Claim(ClaimTypes.AuthenticationMethod, "Cookies")
                        };

                        ClaimsIdentity claimsIdentity = new ClaimsIdentity(sessionClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                        ClaimsPrincipal principal = new ClaimsPrincipal(claimsIdentity);

                        
                        bool result = await _signInManager.CanSignInAsync(user);
                        if (result)
                        {
                            await _signInManager.SignInAsync(user, connexionVM.EstMemorise, "Cookies");
                            if (HttpContext.User.Identity.IsAuthenticated)
                            {
                                TempData[AppConstants.Success] = $"Bienvenue, {user.Prenom}";
                                return RedirectToAction("Index", "Home");
                            }
                        }
                    }
                    catch(Exception exception)
                    {
                        
                    }
                }
                TempData[AppConstants.Error] = $"L'identifiant ou le mot de passe est invalide.";
                return RedirectToAction("Index", "Home");
            }
            TempData[AppConstants.Error] = $"Echec de la connexion.";
            return RedirectToAction("Index","Home");
        }


        public async Task<IActionResult> Deconnexion()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await _signInManager.SignOutAsync();
            TempData[AppConstants.Success] = $"Deconnexion reussie";
            return RedirectToAction("Index", "Home");
        }
    }
}
