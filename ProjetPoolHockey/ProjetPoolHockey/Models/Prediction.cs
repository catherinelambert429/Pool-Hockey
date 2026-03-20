using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetPoolHockey.Models
{
    public class Prediction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Participant")]
        public int ParticipantId { get; set; }

        [ValidateNever]
        public Participant Participant { get; set; }

        [Required]
        [ForeignKey("Serie")]
        public int SerieId { get; set; }

        [ValidateNever]
        public Serie Serie { get; set; }

        [ValidateNever]
        public Choix Choix { get; set; }
    }
}
