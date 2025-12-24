using AutoMapper;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Contracts.Public.PdfService;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.PdfService;
using Expertus.Creatio.Infrastructure.Extensions;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.PdfService;

public class PdfServiceClient : IPdfServiceClient
{
    private readonly IMapper _mapper;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ILogger<PdfServiceClient> _logger;

    public PdfServiceClient(
        IMapper mapper,
        ISysSettingsService sysSettingsService,
        ILogger<PdfServiceClient> logger)
    {
        _mapper = mapper;
        _sysSettingsService = sysSettingsService;
        _logger = logger;
    }

    public async Task SendOrderDataAsync(PdfServiceOrderData data)
    {
        var request = _mapper.Map<OrderDataRequest>(data);
        var url = GetApiUrl();
        var apiKey = GetApiKey();
        try
        {
            await (url + $"/api/v1/orders")
                .WithPdfServiceApiKey(apiKey)
                .PostJsonAsync(request);
        }
        catch (FlurlHttpException ex)
        {
            _logger.LogError(ex, "Pdf Service sending order {@OrderId} data error", data.Id);
            throw;
        }
    }

    public async Task SendReportAsync(PdfServiceReport report)
    {
        var request = _mapper.Map<CreateReportRequest>(report);
        var metadata = JsonSerializer.Serialize(request);
        var url = GetApiUrl();
        var apiKey = GetApiKey();
        using var stream = new MemoryStream(report.File);
        try
        {
            await (url + $"/api/v1/reports")
                .WithPdfServiceApiKey(apiKey)
                .PostMultipartAsync(x =>
                    x.AddString("Metadata", metadata!)
                    .AddFile("File", stream, report.Caption));
        }
        catch (FlurlHttpException ex)
        {
            _logger.LogError(ex, "Pdf Service sending report {@Caption} with error", report.Caption);
            throw;
        }
    }

    public async Task DeleteReportAsync(Guid reportId)
    {
        var url = GetApiUrl();
        var apiKey = GetApiKey();
        try
        {
            await (url + $"/api/v1/reports/" + reportId)
                .WithPdfServiceApiKey(apiKey)
                .DeleteAsync();
        }
        catch (FlurlHttpException ex)
        {
            _logger.LogError(ex, "Pdf Service report with id {@reportId}  with error", reportId);
            throw;
        }
    }

    private string GetApiUrl()
    {
        var url = _sysSettingsService.GetValue<string>(SysSettingsConst.PdfApiUrl);
        if (string.IsNullOrEmpty(url))
        {
            throw new BusinessException("Pdf Service url is empty");
        }

        return url;
    }

    private string GetApiKey()
    {
        var apiKey = _sysSettingsService.GetValue<string>(SysSettingsConst.PdfApiKey);
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new BusinessException("Pdf Servece API key is empty");
        }

        return apiKey;
    }
}
