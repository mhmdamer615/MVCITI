using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TraningMangement.BLL.Custom_Validator
{
    public class NoNumberAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null && value.ToString().Any(char.IsDigit))
                return new ValidationResult("Course name must not contain numbers.");
            return ValidationResult.Success;
        }
    }
}
