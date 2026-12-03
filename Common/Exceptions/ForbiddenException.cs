namespace ArquiteturaBaseApi.Common.Exceptions;

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Acesso proibido.") 
        : base(message, StatusCodes.Status403Forbidden)
    {
    }
}
