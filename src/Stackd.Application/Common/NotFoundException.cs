namespace Stackd.Application.Common;

// Бросается, когда сущность не найдена по идентификатору.
// Наследует ApiException, чтобы WebApi отдавал HTTP 404 со стабильным кодом ошибки
// (ErrorCodes.ResourceNotFound), а фронт подставлял тему по коду.
public class NotFoundException : ApiException
{
    public NotFoundException(string entityName, object key)
        : base(ErrorCodes.ResourceNotFound, Status404, BuildMessage(entityName, key))
    {
        EntityName = entityName;
        Key = key;
    }

    private const int Status404 = 404;

    private static string BuildMessage(string entityName, object key)
        => $"{entityName} с идентификатором '{key}' не найден.";

    public string EntityName { get; }
    public object Key { get; }
}
