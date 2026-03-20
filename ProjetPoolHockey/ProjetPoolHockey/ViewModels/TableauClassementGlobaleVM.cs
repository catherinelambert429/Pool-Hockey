using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;

namespace ProjetPoolHockey.ViewModels
{
    public class TableauClassementGlobaleVM
    {
        public Participant Participant { get; set; }

        public Saison Saison { get; set; }

        public int Pointage { get; set; }
    }
}
