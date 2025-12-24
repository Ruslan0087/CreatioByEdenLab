using Expertus.Creatio.Abstractions.Services;
using System;
using System.Text;

namespace Expertus.Creatio.Core.Services;

public class UniqueCodeService : IUniqueCodeService
{
    private readonly Random _random = new();

    public string GeneratePinCode()
    {
        var firstPart = _random.Next(10000, 99999).ToString();
        var secondPart = _random.Next(10000, 99999).ToString();
        return firstPart + secondPart;
    }

    public string GenerateLicenseCode()
    {
        var builder = new StringBuilder("0003");
        for (var i = 0; i < 5; i++)
        {
            var part = _random.Next(1000, 9999);
            builder.Append('-');
            builder.Append(part);
        }

        return builder.ToString();
    }
}
