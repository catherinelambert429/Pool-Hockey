using System.ComponentModel.DataAnnotations;

namespace ProjetPoolHockey.ViewModels
{
    public class ConnexionVM
    {
        [Required(ErrorMessage = "Ce champs est requis")]
        [Display(Name = "Pseudo / Courriel")]
        public string Identifiant { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string MotDePasse { get; set; }

        [Display(Name = "Se souvenir de moi")]
        public bool EstMemorise { get; set; }
    }
}
