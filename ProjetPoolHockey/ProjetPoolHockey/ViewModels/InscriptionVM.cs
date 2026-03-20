using System.ComponentModel.DataAnnotations;

namespace ProjetPoolHockey.ViewModels
{
    public class InscriptionVM
    {
        [Required(ErrorMessage = "Ce champs est requis")]
        [StringLength(15,MinimumLength = 3, ErrorMessage = "Le {0} doit être entre {2} et {1} caractères.")]
        public string Pseudo { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [StringLength(50)]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [StringLength(50)]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Entrer une adresse courriel valide.")]
        [EmailAddress(ErrorMessage = "Entrer une adresse courriel valide.")]
        public string Courriel { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [DataType(DataType.Password)]
        public string MotPasse { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [DataType(DataType.Password)]
        public string MotPasseConfirmation { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        public bool EstAvise { get; set; }
    }
}
