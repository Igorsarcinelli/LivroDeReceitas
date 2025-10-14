
namespace MyRecipeBook.Application.UseCases.User.Register;

[Serializable]
internal class MyRecipeBookException : Exception
{
    public MyRecipeBookException()
    {
    }

    public MyRecipeBookException(string? message) : base(message)
    {
    }

    public MyRecipeBookException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}