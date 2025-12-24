using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Products.Commands;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Products.Handlers;

public class GenerateBtcNomenclatureCodeHandler : IRequestHandler<GenerateBtcNomenclatureCodeCommand, string>
{
    private readonly IDbContext _dbContext;

    public GenerateBtcNomenclatureCodeHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> Handle(GenerateBtcNomenclatureCodeCommand request, CancellationToken cancellationToken)
    {
        if (request.BtcNomenclatureCode is null || await IsBtcNomenclatureCodeExistsAsync(request.BtcNomenclatureCode))
        {
            var code = await GenerateNewCodeAsync();
            return code;
        }

        return request.BtcNomenclatureCode;
    }

    private async Task<bool> IsBtcNomenclatureCodeExistsAsync(string btcNomenclatureCode)
    {
        var nomenclatureCodeCount = await _dbContext.Products.CountAsync(x => x.BtcNomenclatureCode == btcNomenclatureCode);
        return nomenclatureCodeCount > 0;
    }

    private async Task<string> GenerateNewCodeAsync()
    {
        var random = new Random();
        string newCode;
        do
        {
            newCode = "N" + random.Next(1, 999999999).ToString("D9");
        }
        while (await IsBtcNomenclatureCodeExistsAsync(newCode));

        return newCode;
    }
}
