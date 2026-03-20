using ProjetPoolHockey.Models;

namespace ProjetPoolHockey.ViewModels
{
    public class PredictionVM
    {
        // Identifiant du participant qui fait ses prédictions
        public int ParticipantId { get; set; }

        // Liste des séries/matchs avec les équipes à afficher
        public List<SerieEquipes> SerieEquipes { get; set; }

        // Liste des choix effectués par le participant
        public List<PredictionChoice> Predictions { get; set; }

        // Si true, la page est en mode saisie ; sinon, en mode consultation
        public bool IsEditable { get; set; } = true;

    }
    public class PredictionChoice
    {
        // L’identifiant de la série (match) pour ce choix.
        public int SerieId { get; set; }

        // L’identifiant de l’équipe sélectionnée (gagnante).
        public int PredictedWinnerId { get; set; }

        // La case attribuée (valeur entre 1 et 15).
        public int PredictionValue { get; set; }

        // statut série
        public int StatutSerie { get; set; }
        
        // Numéro ronde
        public int RondeNumber { get; set; }
    }
}
