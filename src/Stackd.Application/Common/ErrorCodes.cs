namespace Stackd.Application.Common;

// Пул стабильных строковых кодов ошибок (ключей) для API.
// Фронтенд подставляет локализованную тему (message) по этому коду,
// не завися от текста ответа. Значения неизменяемы: менять состав можно,
// но не уже опубликованные строки.
public static class ErrorCodes
{
    // Общие / входные данные
    public const string ValidationFailed = "validation_failed";
    public const string BadRequest = "bad_request";
    public const string InvalidIdentifier = "invalid_identifier";

    // Существование ресурсов
    public const string ResourceNotFound = "resource_not_found";

    // Конфликты состояния
    public const string ResourceConflict = "resource_conflict";
    public const string RelationAlreadyExists = "relation_already_exists";

    // Ограничения БД
    public const string UniquenessViolation = "uniqueness_violation";
    public const string ForeignKeyViolation = "foreign_key_violation";

    // Внутренние
    public const string InternalError = "internal_error";
}
