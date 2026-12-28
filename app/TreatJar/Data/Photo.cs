namespace TreatJar.Data;

/// <summary>A pet's photo, already shrunk in the visitor's browser. Only checked and kept here, never changed.</summary>
public sealed record Photo(byte[] Bytes, string ContentType)
{
    public const int MostBytes = 600_000;

    /// <summary>Works out what the file is from its first bytes: a name or label can say anything.</summary>
    public static Photo? Read(byte[] bytes)
    {
        if (bytes.Length is < 100 or > MostBytes) return null;
        var type = bytes is [0xFF, 0xD8, 0xFF, ..] ? "image/jpeg"
            : bytes is [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A, ..] ? "image/png"
            : null;
        // A phone's original can carry the place it was taken. Shrinking in the browser drops that, so refuse one that still has it.
        if (type is null || bytes.AsSpan().IndexOf("Exif\0"u8) >= 0) return null;
        return new(bytes, type);
    }
}
