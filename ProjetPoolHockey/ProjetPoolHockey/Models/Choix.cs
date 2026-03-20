using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetPoolHockey.Models
{
    public class Choix
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Range(1, 15)]
        public int Point { get; set; }

        [Required]
        public bool EstBon { get; set; } = false;

        [Required]
        public int EquipeId { get; set; }

        public string Logo { get; set; }

        [Required]
        [ForeignKey("Prediction")]
        public int PredictionId { get; set; }

        [ValidateNever]
        public Prediction Prediction { get; set; }
    }
}
