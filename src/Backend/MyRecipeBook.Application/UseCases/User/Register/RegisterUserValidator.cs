using FluentValidation;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Exceptions;

namespace MyRecipeBook.Application.UseCases.User.Register;
public class RegisterUserValidator : AbstractValidator<RequestRegisterUserJson>
{
    public RegisterUserValidator()
    {
        RuleFor(user => user.Name).NotEmpty().WithMessage(ResourceMessagesException.NAME_EMPTY); // Name não pode ser nulo
        RuleFor(user => user.Email).NotEmpty().WithMessage(ResourceMessagesException.EMAIL_EMPTY); // Email não pode ser nulo
        RuleFor(user => user.Email).EmailAddress().WithMessage(ResourceMessagesException.EMAIL_VALIDATOR); // Email tem que ser válido
        RuleFor(user => user.Password.Length).GreaterThanOrEqualTo(6).WithMessage(ResourceMessagesException.LENGTH_PASSWORD); // Senha tem que ser maior ou igual a 6 digitos
    }
}
