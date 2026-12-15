using System.ComponentModel.DataAnnotations;

namespace Shelter_Hervas.Domain.Validations;

public static class EntityInputValidator
{
    public static void Validate(IEnumerable<object> entities)
    {
        foreach (var entity in entities)
        {
            var validationContext = new ValidationContext(entity);
            Validator.ValidateObject(entity, validationContext, validateAllProperties: true);
        }
    }
}