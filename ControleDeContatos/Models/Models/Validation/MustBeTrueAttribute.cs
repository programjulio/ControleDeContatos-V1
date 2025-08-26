using System.ComponentModel.DataAnnotations;

namespace ControleDeContatos.Models.Validation
{
    public class MustBeTrueAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is bool b && b)
                return ValidationResult.Success;
            return new ValidationResult(ErrorMessage ?? "É necessário confirmar que a documentação está em dia.");
        }
    }
}
