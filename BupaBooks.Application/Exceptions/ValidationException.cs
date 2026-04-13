using FluentValidation.Results;

namespace BupaBooks.Application.Exceptions
{
    public class ValidationException : Exception
    {
        public List<string> ValidationErrors { get; set; }
        //TODO: refine after implementing FluentValidation
        public ValidationException(ValidationResult validationResult)
        { 
            ValidationErrors = new List<string>();

            foreach (var validationError in validationResult.Errors)
            {
                ValidationErrors.Add(validationError.ErrorMessage);
            }
        }
    }
}
