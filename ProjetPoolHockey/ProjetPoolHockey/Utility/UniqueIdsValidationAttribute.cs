using System.ComponentModel.DataAnnotations;

namespace ProjetPoolHockey.Utility
{
    public class UniqueIdsValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Récupérer l'objet complet (modèle) dans lequel les propriétés sont définies
            var objectInstance = validationContext.ObjectInstance;
            var properties = objectInstance.GetType().GetProperties();

            // Créer une liste pour stocker toutes les valeurs des équipes
            var selectedIds = new HashSet<int>();
            var duplicateIds = new List<int>();

            // Boucle sur toutes les propriétés du modèle
            foreach (var property in properties)
            {
                // Si la propriété est un int (ID de l'équipe)
                if (property.PropertyType == typeof(int))
                {
                    var valueOfProperty = (int)property.GetValue(objectInstance);

                    // Si l'ID est déjà dans la liste, alors c'est un doublon
                    if (valueOfProperty != 0 && !selectedIds.Add(valueOfProperty))
                    {
                        // Si c'est un doublon, on l'ajoute à la liste des doublons
                        duplicateIds.Add(valueOfProperty);
                    }
                }
            }

            // Si des doublons sont trouvés, on génère un message d'erreur pour chaque doublon
            if (duplicateIds.Any())
            {
                foreach (var duplicateId in duplicateIds.Distinct())
                {
                    // Générer un message pour chaque doublon
                    var errorMessage = $"Une équipe ne doit être sélectionnée qu'une seule fois.";
                    return new ValidationResult(errorMessage);
                }
            }

            // Si aucune erreur, la validation est réussie
            return ValidationResult.Success;
        }
    }

}
