namespace Stackd.Application.Common;

// Базовое исключение прикладного слоя, несущее стабильный код ошибки (ErrorCodes)
// и желаемый HTTP-статус. WebApi транслирует его в ProblemDetails с расширением "code",
// поэтому фронтенд определяет тему ошибки по коду, а не по тексту.
public class ApiException : Exception
{
    public ApiException(string code, int statusCode, string message)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }
    public int StatusCode { get; }
}
