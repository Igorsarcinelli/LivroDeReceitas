using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;

namespace MyRecipeBook.Application.UseCases.User.Register;
public class RegisterUserUseCase
{
    public ResponseRegisteredUserJson Execute(RequestRegisterUserJson request)
    {
        // Validar a request

        //Mapear a request em uma entidade

        //Criptografia da senha

        //Salvar no banco de dados

        return new ResponseRegisteredUserJson { Nome = request.Name };
    }
}
