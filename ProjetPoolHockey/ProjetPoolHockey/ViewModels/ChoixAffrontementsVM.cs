using ProjetPoolHockey.Utility;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProjetPoolHockey.ViewModels
{
    [UniqueIdsValidation]
    public class ChoixAffrontementsVM
    {
        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecCentrale_Serie1_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecCentrale_Serie1_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecCentrale_Serie2_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecCentrale_Serie2_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecPacifique_Serie1_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecPacifique_Serie1_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecPacifique_Serie2_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssOuest_SecPacifique_Serie2_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecAtlantique_Serie1_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecAtlantique_Serie1_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecAtlantique_Serie2_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecAtlantique_Serie2_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecMetropolitaine_Serie1_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecMetropolitaine_Serie1_Equipe2_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecMetropolitaine_Serie2_Equipe1_Id { get; set; }

        [Required(ErrorMessage ="Ce champ est requis")]
        public int AssEst_SecMetropolitaine_Serie2_Equipe2_Id { get; set; }
    }
}
