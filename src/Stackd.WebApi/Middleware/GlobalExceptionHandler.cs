using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stackd.Application.Common;

namespace Stackd.WebApi.Middleware;

// Транслирует исключения прикладного слоя в ProblemDetails с расширением "code".
// Все управляемые ошибки наследуют ApiException и несут стабильный код из ErrorCodes,
// поэтому фронт подставляет тему (текст) по коду, игнорируя Message.
// Дополнительно перехватываются нарушения целостности БД (PostgreSQL/Npgsql),
// которые иначе превратились бы в непрозрачный HTTP 500.
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    // Коды ошибок PgException (SQLSTATE).
    private const string UniqueViolation = "23505";
    private const string ForeignKeyViolation = "23503";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, code, detail) = Translate(exception);
        if (code is null)
            return false;

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = TitleFor(status),
            Detail = detail,
            Extensions = { ["code"] = code }
        }, cancellationToken);

        return true;
    }

    private static (int Status, string? Code, string? Detail) Translate(Exception exception)
        => exception switch
        {
            ApiException api => (api.StatusCode, api.Code, api.Message),

            // Нарушения схемы БД раскрываем через внутренний exception Npgsql.
            DbUpdateException dbUpdate when dbUpdate.InnerException is not null
                => TranslateDbUpdate(dbUpdate.InnerException),

            _ => (0, null, null)
        };

    private static (int, string?, string?) TranslateDbUpdate(Exception inner)
    {
        var sqlState = inner.GetType()
            .GetProperty("SqlState")?
            .GetValue(inner) as string;

        return sqlState switch
        {
            UniqueViolation => (
                StatusCodes.Status409Conflict,
                ErrorCodes.UniquenessViolation,
                "Нарушение уникальности: запись с таким значением уже существует."),

            ForeignKeyViolation => (
                StatusCodes.Status422UnprocessableEntity,
                ErrorCodes.ForeignKeyViolation,
                "Связанная запись не существует или всё ещё на неё ссылается."),

            _ => (
                StatusCodes.Status500InternalServerError,
                ErrorCodes.InternalError,
                "Не удалось сохранить изменения в базе данных.")
        };
    }

    private static string TitleFor(int status)
        => status switch
        {
            StatusCodes.Status400BadRequest => "Некорректный запрос",
            StatusCodes.Status404NotFound => "Ресурс не найден",
            StatusCodes.Status409Conflict => "Конфликт",
            StatusCodes.Status422UnprocessableEntity => "Несовместимые данные",
            _ => "Внутренняя ошибка сервера"
        };
}
