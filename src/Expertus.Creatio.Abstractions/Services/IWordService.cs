using System.IO;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IWordService
{
    Task<byte[]?> ReplaceImageByTagAsync(Stream sourceFileStream, string imageTag, Stream imageStream);
}
