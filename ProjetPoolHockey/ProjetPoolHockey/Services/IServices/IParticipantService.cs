using Microsoft.AspNetCore.Mvc;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.ViewModels;

namespace ProjetPoolHockey.Services.IServices
{
    public interface IParticipantService : IServiceBaseAsync<Participant>
    {
        Task<List<ScoreParticipantsVM>> GetScoreParticipantsVM();
        Task<List<ClassementVM>> GetListClassementVM();
        Task<PredictionVM> GetPredictionViewModelAsync(int participantId, bool isEditable);
        Task<string> ProcessPredictionsAsync(PredictionVM model);

        Task<PartiesGagnantesVM> ObtenirResultatsPartiesAsync();

        List<Groupe> TrouverTousLesGroupes();
        Task<Participant> TrouverPremierParticipantAsync(int id);
        ClassementVM ColorerLesPredictionsRougesVerts(Participant participant, List<Serie> series, ClassementVM classementVM);
    }
}
