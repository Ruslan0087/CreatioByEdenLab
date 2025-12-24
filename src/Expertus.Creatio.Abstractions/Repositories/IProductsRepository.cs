using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IProductsRepository
{
    Task<Guid?> GetProductDirectionIdAsync(Guid id);
}
