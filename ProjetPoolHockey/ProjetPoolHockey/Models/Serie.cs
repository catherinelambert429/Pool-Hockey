using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ProjetPoolHockey.Utility;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetPoolHockey.Models
{
    public class Serie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Statut Statut { get; set; }

        public int? GagnantId { get; set; } = null;

        [ForeignKey("Ronde")]
        public int RondeId { get; set; }

        [ValidateNever]
        public Ronde Ronde { get; set; }

        [ValidateNever]
        public List<Prediction> Predictions { get; set; }
        
        [ValidateNever]
        public List<SerieEquipes> SerieEquipes { get; set; }

    }
}
