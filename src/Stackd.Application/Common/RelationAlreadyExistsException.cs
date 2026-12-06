namespace Stackd.Application.Common;

// Связь уже назначена (детерминированный Pid UUIDv5 уже присутствует).
// WebApi транслирует в HTTP 409 с кодом ErrorCodes.RelationAlreadyExists.
public sealed class RelationAlreadyExistsException : ApiException
{
    public RelationAlreadyExistsException(string relationName, string pid)
        : base(
            ErrorCodes.RelationAlreadyExists,
            409,
            $"Связь '{relationName}' с идентификатором '{pid}' уже существует.")
    {
        RelationName = relationName;
        Pid = pid;
    }

    public string RelationName { get; }
    public string Pid { get; }
}
