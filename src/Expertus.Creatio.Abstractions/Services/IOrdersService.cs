using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IOrdersService
{
    Task<int> GenerateNumberAsync();
}
