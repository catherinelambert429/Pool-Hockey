using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Mono.TextTemplating;
using ProjetPoolHockey.Utility;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetPoolHockey.Models
{
    public class Ronde
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Range(1,4)]
        public int Numero { get; set; }

        [Required]
        public Statut Statut { get; set; }

        [Required]
        [ForeignKey("Saison")]
        public int SaisonId { get; set; }

        [ValidateNever]
        public Saison Saison { get; set; }

        [ValidateNever]
        public List<Serie> Series { get; set; }
    }
}
