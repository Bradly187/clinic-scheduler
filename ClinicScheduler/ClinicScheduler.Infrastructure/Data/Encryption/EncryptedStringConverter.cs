using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ClinicScheduler.Infrastructure.Data.Encryption;

/// <summary>
/// A value converter that encrypts string values before writing them to the database
/// and decrypts them when reading from the database using ASP.NET Core Data Protection.
/// Rows written before encryption was introduced hold plain text; those are returned as-is
/// and become encrypted the next time the value is changed.
/// </summary>
public class EncryptedStringConverter : ValueConverter<string?, string?>
{
    // Every Data Protection payload starts with the magic header 09 F0 C9 F0, which is
    // "CfDJ8" in base64url.
    private const string ProtectedPayloadPrefix = "CfDJ8";

    public EncryptedStringConverter(IDataProtector protector, ConverterMappingHints? mappingHints = null)
        : base(
            v => v == null ? null : protector.Protect(v),
            v => Decrypt(protector, v),
            mappingHints)
    {
    }

    // A value that has the header but cannot be decrypted (lost key, tampering) still throws.
    private static string? Decrypt(IDataProtector protector, string? value) =>
        value is null || !value.StartsWith(ProtectedPayloadPrefix, StringComparison.Ordinal)
            ? value
            : protector.Unprotect(value);
}
