namespace Expertus.Creatio.Abstractions.Validation;

public interface IAccountValidator
{
    void ValidateDRFO(string? drfo);
    void ValidateIPN(string? ipn);
}
