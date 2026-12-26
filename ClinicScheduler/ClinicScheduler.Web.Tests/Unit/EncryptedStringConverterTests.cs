using System.Security.Cryptography;
using ClinicScheduler.Infrastructure.Data.Encryption;
using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;

namespace ClinicScheduler.Web.Tests.Unit;

public class EncryptedStringConverterTests
{
    private static EncryptedStringConverter NewConverter() =>
        new(new EphemeralDataProtectionProvider().CreateProtector("test"));

    [Theory]
    [InlineData("555-0100")]
    [InlineData("Prefers mornings")]
    [InlineData("")]
    public void Reading_PlainTextWrittenBeforeEncryption_ReturnsItUnchanged(string legacy)
    {
        NewConverter().ConvertFromProvider(legacy).Should().Be(legacy);
    }

    [Fact]
    public void Writing_EncryptsAndReadsBack()
    {
        var converter = NewConverter();

        var stored = (string?)converter.ConvertToProvider("555-0100");

        stored.Should().StartWith("CfDJ8").And.NotContain("555-0100");
        converter.ConvertFromProvider(stored).Should().Be("555-0100");
    }

    [Fact]
    public void Reading_ValueEncryptedWithAnotherKey_StillThrows()
    {
        var stored = NewConverter().ConvertToProvider("555-0100");

        var act = () => NewConverter().ConvertFromProvider(stored);

        act.Should().Throw<CryptographicException>();
    }
}
