using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ProjetPoolHockey.Models
{
    public class Groupe
    {
        public int Id { get; set; }

        public string Nom { get; set; }

        public string CodeInvitation { get; set; }

        public string Admin_ParticipantId { get; set; }
        
        [ValidateNever]
        public List <Participant> Participants { get; set; }

    }
}
