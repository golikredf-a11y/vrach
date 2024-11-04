using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace EmailSendings // Замените на ваше пространство имен
{
    public class ListLengthAttribute : ValidationAttribute
    {
        private readonly int _maxLength;
        private readonly int _minLength;

        public ListLengthAttribute(int maxLength, int minLength = 0)
        {
            _maxLength = maxLength;
            _minLength = minLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is IList list)
            {
                if (list.Count < _minLength)
                {
                    return new ValidationResult($"Список должен содержать минимум {_minLength} элементов.");
                }

                if (list.Count > _maxLength)
                {
                    return new ValidationResult($"Список не может содержать более {_maxLength} элементов.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
