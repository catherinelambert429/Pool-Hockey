using ProjetPoolHockey.Models;

namespace ProjetPoolHockey.Services.IServices
{
    public interface IRondeService: IServiceBaseAsync<Ronde>
    {
        Task<List<Ronde>> GetAllRondesAsync();
        Task<Ronde?> GetRondeByIdAsync(int id);
        Task<Ronde> GetRondeEnCours();
        Task<bool> UpdateRondeAsync(Ronde ronde);
    }
}
