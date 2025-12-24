namespace Expertus.Creatio.Abstractions.Services;

public interface IUniqueCodeService
{
    string GeneratePinCode();

    string GenerateLicenseCode();
}
