using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetPoolHockey.Models
{
    public class Participant: IdentityUser<int>
    {
        [Required(ErrorMessage = "Ce champs est requis")]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "Le {0} doit être entre {2} et {1} caractères.")]
        public string Pseudo { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [StringLength(50)]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string? Cellulaire { get; set; } = null;

        [Required(ErrorMessage = "Ce champs est requis")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Entrer une adresse courriel valide.")]
        [EmailAddress(ErrorMessage = "Entrer une adresse courriel valide.")]
        public string Courriel { get; set; }

        [Required(ErrorMessage = "Ce champs est requis")]
        [DataType(DataType.Password)]
        public string MotPasse { get; set; }

        [Display(Name = "Notifié")]
        public bool EstAvise { get; set; }

        [NotMapped]
        public bool? EstAdmin { get; set; }

        [ValidateNever]
        public List<Groupe> Groupes { get; set; }

        [ValidateNever]
        public List<Prediction> Predictions { get; set; }
    }
}
