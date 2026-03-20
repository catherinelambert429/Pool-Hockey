using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ProjetPoolHockey.Models
{
    public class Equipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [Required]
        [StringLength(3)]
        [RegularExpression(@"^[A-Z]+$")]
        public string AbreviationNom { get; set; }

        [Required]
        [Url]
        public string Logo { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z\s]+$")]
        public string Association { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z\s]+$")]
        public string Section { get; set; }

        [Range(1,16)]
        public int ClassementAssociation { get; set; }

        [Range(1, 8)]
        public int ClassementSection { get; set; }

        [ValidateNever]
        public List<SerieEquipes> SerieEquipes { get; set; }
    }
}
