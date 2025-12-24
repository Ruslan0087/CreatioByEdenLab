using System.Text.RegularExpressions;

namespace Expertus.Creatio.Data;

public static class RegularExpressions
{
    public static readonly Regex Exactly10ConsecutiveDigits = new(@"(?<!\d)\d{10}(?!\d)", RegexOptions.Compiled);
    public static readonly Regex Exactly5ConsecutiveDigits = new(@"(?<!\d)\d{5}(?!\d)", RegexOptions.Compiled);
    public static readonly Regex Exactly8Or10Or12Lenght = new(@"^\d{8}$|^\d{10}$|^\d{12}$", RegexOptions.Compiled);
    public static readonly Regex OnlyDigits = new(@"\D", RegexOptions.Compiled);
}
