using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Model
{
    public class TwoDecimalPlacesAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is decimal decimalValue)
            {
                var rounded = Math.Round(decimalValue, 2, MidpointRounding.AwayFromZero);
                var scale = BitConverter.GetBytes(decimal.GetBits(decimalValue)[3])[2];

                if (scale > 2)
                {
                    var errorMessage = FormatErrorMessage(validationContext.DisplayName);
                    return new ValidationResult(errorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }

    public class FourDecimalPlacesAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is decimal decimalValue)
            {
                var rounded = Math.Round(decimalValue, 2, MidpointRounding.AwayFromZero);
                var scale = BitConverter.GetBytes(decimal.GetBits(decimalValue)[3])[2];

                if (scale > 4)
                {
                    var errorMessage = FormatErrorMessage(validationContext.DisplayName);
                    return new ValidationResult(errorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }
}
