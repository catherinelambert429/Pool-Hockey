using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;

namespace ProjetPoolHockey.Services
{
    public class RondeService : ServiceBaseAsync<Ronde>, IRondeService
    {
        public RondeService(ProjetPoolHockeyContext context) : base(context) { }


        public async Task<List<Ronde>> GetAllRondesAsync()
        {
            return await _context.Rondes.Include(r => r.Saison).ToListAsync();
        }


        public async Task<Ronde?> GetRondeByIdAsync(int id)
        {
            return await _context.Rondes.Include(r => r.Saison).FirstOrDefaultAsync(r => r.Id == id);
        }


        public async Task<Ronde> GetRondeEnCours()
        {
            return await _context.Rondes.Where(r => r.Statut == Statut.EnCours).SingleOrDefaultAsync();
        }


        public async Task<bool> UpdateRondeAsync(Ronde ronde)
        {
            var originalRonde = await _context.Rondes.AsNoTracking().FirstOrDefaultAsync(r => r.Id == ronde.Id);
            if (originalRonde == null)
            {
                return false;
            }

            if (originalRonde.Statut == Statut.EnCours && ronde.Statut == Statut.EnAttente)
            {
                return false;
            }

            var seriesList = await _context.Series.Where(s => s.Ronde.Id == ronde.Id).ToListAsync();
            bool allSeriesFinished = seriesList.Any() && seriesList.All(s => s.Statut == Statut.Fini);

            if (ronde.Statut == Statut.Fini && (!seriesList.Any() || !allSeriesFinished))
            {
                return false;
            }

            if (ronde.Statut != Statut.EnCours)
            {
                var rondeSuivante = _context.Rondes
                    .Where(r => r.Statut == Statut.EnAttente)
                    .OrderBy(r => r.Numero)
                    .FirstOrDefault();

                if (rondeSuivante != null)
                {
                    rondeSuivante.Statut = Statut.EnCours;
                }
            }

            _context.Update(ronde);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
