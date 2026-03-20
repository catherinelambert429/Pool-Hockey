using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ProjetPoolHockey.Utility;
using System.ComponentModel.DataAnnotations;

namespace ProjetPoolHockey.Models
{
    public class Saison
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Nom { get; set; }

        public Statut Statut { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DateDebut { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DateFin { get; set; }

        [ValidateNever]
        public List<Ronde> Rondes { get; set; }
    }
}
