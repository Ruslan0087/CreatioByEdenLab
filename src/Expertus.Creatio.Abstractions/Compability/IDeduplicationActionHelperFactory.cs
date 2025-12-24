namespace Expertus.Creatio.Abstractions.Compability;

public interface IDeduplicationActionHelperFactory
{
    IDeduplicationActionHelper Create(string schemaName);
}
