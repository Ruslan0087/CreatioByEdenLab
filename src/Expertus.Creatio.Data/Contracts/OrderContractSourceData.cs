using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Data.Contracts;

public record OrderContractSourceData(
    Order Order,
    string PrintName,
    Guid ContractTypeId,
    ContractKind Index);
