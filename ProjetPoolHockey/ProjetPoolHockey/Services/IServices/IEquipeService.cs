using Microsoft.AspNetCore.Mvc.Rendering;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.ViewModels;

namespace ProjetPoolHockey.Services.IServices
{
    public interface IEquipeService : IServiceBaseAsync<Equipe>
    {
        Task<SeriesVM> GetSeriesAsync();

        Task<SelectList> GetEquipes(string association);

        Task<bool> VerifierSeriesDejaChoisies();

        Task<ChoixAffrontementsVM> GetEquipesChoisies();

        Task<List<string>> GetTricodeFullName();

        Task EnregistrerSeries1ereRonde(ChoixAffrontementsVM choixAffrontementsVM);

        Task<List<SerieEquipes>> ListScoreSerieAsync();

        void UpdateRonde(RondesVM ronde);

        Task<List<SerieEquipes>> GetRoundAsync(int nbrAvant, int nbrRecupere);

        Task<RondesVM> RemplireRound();
    }
}
