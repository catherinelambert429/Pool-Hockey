using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;

namespace ProjetPoolHockey.Controllers
{
    public class RondeController : Controller
    {
        private readonly ProjetPoolHockeyContext _context;

        private readonly IRondeService _serviceRonde;
        public RondeController(ProjetPoolHockeyContext context, IRondeService serviceRonde)
        {
            _context = context;
            _serviceRonde = serviceRonde;
        }

        public async Task<IActionResult> Index()
        {           
            return View(await _serviceRonde.GetAllRondesAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ronde = await _serviceRonde.GetRondeByIdAsync((int)id);

            if (ronde == null)
            {
                return NotFound();
            }

            return View(ronde);
        }       

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ronde = await _serviceRonde.GetByIdAsync((int)id);
            if (ronde == null)
            {
                return NotFound();
            }         

            ViewData["SaisonId"] = new SelectList(_context.Saisons, "Id", "Nom", ronde.SaisonId);
            return View(ronde);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Numero,Statut,SaisonId")] Ronde ronde)
        {
            if (id != ronde.Id)
            {
                return NotFound();
            }

            // Récupérer la version originale de la ronde pour comparer l'état précédent.
            var originalRonde = await _context.Rondes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (originalRonde != null)
            {
                // Ne pas permettre de changer de EnCours à EnAttente.
                if (originalRonde.Statut == Statut.EnCours && ronde.Statut == Statut.EnAttente)
                {
                    ModelState.AddModelError("", "La ronde en cours ne peut pas revenir à EnAttente.");
                }
            }

            // Obtient la liste des séries associées à cette ronde.
            var seriesList = await _context.Series.Where(s => s.Ronde.Id == ronde.Id).ToListAsync();

            // Nous considérons que les séries sont "terminées" uniquement s'il existe au moins une série et que toutes ont un Statut == Fini.
            bool allSeriesFinished = seriesList.Any() && seriesList.All(s => s.Statut == Statut.Fini);

            // Si l'on tente de marquer la ronde comme Fini et que les conditions ne sont pas remplies, l'erreur est ajoutée.
            if (ronde.Statut == Statut.Fini && (!seriesList.Any() || !allSeriesFinished))
            {
                ModelState.AddModelError("", "Il n'est pas possible de marquer la ronde comme Fini tant qu'il n'y a pas de séries terminées et complètement choisies.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Appel du service pour mettre à jour la ronde
                    var updateSuccess = await _serviceRonde.UpdateRondeAsync(ronde);
                    if (updateSuccess)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        // En cas d'échec, renvoyer l'utilisateur à l'édition avec un message d'erreur
                        ModelState.AddModelError("", "Une erreur s'est produite lors de la mise à jour de la ronde.");
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RondeExists(ronde.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["SaisonId"] = new SelectList(_context.Saisons, "Id", "Nom", ronde.SaisonId);
            return View(ronde);
        }       
        
        private bool RondeExists(int id)
        {
            return _context.Rondes.Any(e => e.Id == id);
        }
    }
}
