namespace TreatJar.Data;

/// <summary>A pet's photo, already shrunk in the visitor's browser. Only checked and kept here, never changed.</summary>
public sealed record Photo(byte[] Bytes, string ContentType)
{
    public const int MostBytes = 600_000;

    /// <summary>Works out what the file is from its first bytes: a name or label can say anything.</summary>
    public static Photo? Read(byte[] bytes)
    {
        if (bytes.Length is < 100 or > MostBytes) return null;
        if (bytes is not [0xFF, 0xD8, 0xFF, ..]) return null;      // the browser always sends a JPEG
        // A phone's original can carry the place it was taken. Shrinking in the browser drops that, so refuse one that still has it.
        if (bytes.AsSpan().IndexOf("Exif\0"u8) >= 0 || bytes.AsSpan().IndexOf("ns.adobe.com/xap"u8) >= 0) return null;
        return new(bytes, "image/jpeg");
    }
}
