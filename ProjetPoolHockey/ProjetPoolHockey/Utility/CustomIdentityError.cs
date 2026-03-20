using Microsoft.AspNetCore.Identity;

namespace ProjetPoolHockey.Utility
{
    public class CustomIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
        {
            return new IdentityError
            {
                Code = "PasswordTooShort",
                Description = $"Le mot de passe doit comporter au moins {length} caractères."
            };
        }
        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError
            {
                Code = "DuplicateUserName",
                Description = $"Le pseudo '{userName}' est déjà utilisé."
            };
        }

        public override IdentityError DuplicateEmail(string email)
        {
            return new IdentityError
            {
                Code = "DuplicateEmail",
                Description = $"L'email '{email}' est déjà utilisé."
            };
        }

        public override IdentityError PasswordMismatch()
        {
            return new IdentityError
            {
                Code = "PasswordMismatch",
                Description = "L'ancien mot de passe que vous avez saisi est incorrect. Veuillez réessayer."
            };
        }
    }
}
