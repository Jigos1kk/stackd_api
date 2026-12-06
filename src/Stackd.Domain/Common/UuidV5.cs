using System.Security.Cryptography;
using System.Text;

namespace Stackd.Domain.Common;

// Реализация UUIDv5 (RFC 4122, namespace + имя, хэш SHA-1).
// .NET не предоставляет встроенного генератора v5, поэтому вычисление здесь.
// Используется для детерминированных Pid связующих записей.
public static class UuidV5
{
    // Имя (name) кодируется как UTF-8 байты его строкового представления —
    // детерминированно и независимо от платформенного порядка байт Guid.
    public static Guid Create(Guid namespaceId, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return Create(namespaceId, Encoding.UTF8.GetBytes(name));
    }

    public static Guid Create(Guid namespaceId, byte[] name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return Create(namespaceId, name.AsSpan());
    }

    private static Guid Create(Guid namespaceId, ReadOnlySpan<byte> name)
    {
        // Байты namespace в сетевом порядке (big-endian), как предписывает RFC 4122.
        Span<byte> nsBytes = stackalloc byte[16];
        TryWriteBigEndian(namespaceId, nsBytes);

        using var sha1 = SHA1.Create();
        var hash = sha1.ComputeHash(Concat(nsBytes, name));

        var guidBytes = new byte[16];
        hash.AsSpan(0, 16).CopyTo(guidBytes);

        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50); // версия 5
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80); // variant RFC 4122

        return FromBigEndianBytes(guidBytes);
    }

    private static byte[] Concat(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right)
    {
        var buffer = new byte[left.Length + right.Length];
        left.CopyTo(buffer);
        right.CopyTo(buffer.AsSpan(left.Length));
        return buffer;
    }

    // Guid.ToByteArray() отдаёт первые три поля little-endian; для хэширования
    // их нужно развернуть в big-endian (сетевой порядок).
    private static void TryWriteBigEndian(Guid value, Span<byte> destination)
    {
        var bytes = value.ToByteArray();

        // Data1 (4 байта), Data2 (2), Data3 (2) — разворачиваем каждый блок.
        (bytes[0], bytes[3]) = (bytes[3], bytes[0]);
        (bytes[1], bytes[2]) = (bytes[2], bytes[1]);
        (bytes[4], bytes[5]) = (bytes[5], bytes[4]);
        (bytes[6], bytes[7]) = (bytes[7], bytes[6]);

        bytes.AsSpan().CopyTo(destination);
    }

    // Обратная к TryWriteBigEndian: принимает канонические big-endian байты UUID
    // и восстанавливает Guid (который внутри хранит поля в little-endian).
    private static Guid FromBigEndianBytes(ReadOnlySpan<byte> bigEndian)
    {
        Span<byte> bytes = stackalloc byte[16];
        bigEndian.CopyTo(bytes);

        (bytes[0], bytes[3]) = (bytes[3], bytes[0]);
        (bytes[1], bytes[2]) = (bytes[2], bytes[1]);
        (bytes[4], bytes[5]) = (bytes[5], bytes[4]);
        (bytes[6], bytes[7]) = (bytes[7], bytes[6]);

        return new Guid(bytes);
    }
}
