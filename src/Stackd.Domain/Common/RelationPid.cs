namespace Stackd.Domain.Common;

// Конвенция вычисления Pid связующих записей (UUIDv5).
// Порядок фиксирован: namespace — то, что назначается (например, Guid пользователя),
// name — кому назначается (например, Guid воркспейса). Детерминированность Pid
// позволяет проверять существование связи без хранения отдельного флага.
public static class RelationPid
{
    public static Guid Compute(Guid assigned, Guid target)
        => UuidV5.Create(assigned, target.ToString("D"));

    public static Guid Compute(Guid assigned, string target)
        => UuidV5.Create(assigned, target);
}
