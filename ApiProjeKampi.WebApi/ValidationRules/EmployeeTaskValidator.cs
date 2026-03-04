using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class EmployeeTaskValidator : AbstractValidator<EmployeeTask>
    {
        public EmployeeTaskValidator() { }
    }
}
