using System.ComponentModel.DataAnnotations;

namespace Area_VAlidation.Validations
{
    public class MinAgeValidationAttributes : ValidationAttribute
    {
        int _minimumAge;
        public MinAgeValidationAttributes(int MinimumAge)
        { _minimumAge = MinimumAge; }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            DateTime now = DateTime.Now;
            DateTime inputDate = (DateTime) value;

            var yearDiff = now.Year - inputDate.Year;

            if (_minimumAge > yearDiff)
            { 
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult($"minimum age should be greater than {_minimumAge}");
            }
        }

 
    }
}
