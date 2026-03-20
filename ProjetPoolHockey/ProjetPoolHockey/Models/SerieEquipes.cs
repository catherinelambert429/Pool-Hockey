using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetPoolHockey.Models
{
    public class SerieEquipes
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Equipe1")]
        public int Equipe1Id { get; set; }

        [ValidateNever]
        public Equipe Equipe1 { get; set; }

        public int Equipe1_Score { get; set; } = 0;

        [ForeignKey("Equipe2")]
        public int Equipe2Id { get; set; }

        [ValidateNever]
        public Equipe Equipe2 { get; set; }

        public int Equipe2_Score { get; set; } = 0;

        [ForeignKey("Serie")]
        public int SerieId { get; set; }

        [ValidateNever]
        public Serie Serie { get; set; }
    }
}
