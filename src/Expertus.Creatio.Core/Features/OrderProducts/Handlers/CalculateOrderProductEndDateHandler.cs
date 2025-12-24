using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.OrderProducts.Queries;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.OrderProducts.Handlers;

public class CalculateOrderProductEndDateHandler
    : IRequestHandler<CalculateOrderProductEndDateQuery, DateTime?>
{
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ILocalizationStorage _localizationStorage;

    public CalculateOrderProductEndDateHandler(
        IDbContext dbContext,
        IDateTimeService dateTimeService,
        ISysSettingsService sysSettingsService,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
        _sysSettingsService = sysSettingsService;
        _localizationStorage = localizationStorage;
    }

    public async Task<DateTime?> Handle(
        CalculateOrderProductEndDateQuery request,
        CancellationToken cancellationToken)
    {
        var sourceOrder = await FindSourceOrder(request.OrderId, cancellationToken);
        var product = await FetchProductAsync(request.ProductId, cancellationToken);
        var lot = await FetchLotAsync(request.LotId, sourceOrder, cancellationToken);

        var (availableStartDates, error) = await GetAvailableStartDatesAsync(request.OrderId, product, lot, cancellationToken);
        if (availableStartDates.Contains(request.StartDate) && request.StartDate >= lot.BtcLotStartDateSales!.Value)
        {
            var endDate = GetEndDate(product, request.StartDate, request.Interval);
            return endDate;
        }

        throw new BusinessException(error);
    }

    private async Task<Product?> FetchProductAsync(
        Guid? productId,
        CancellationToken cancellationToken)
    {
        if (productId is null)
        {
            return null;
        }

        return await _dbContext.Products
            .AsNoTracking()
            .Include(x => x.BtcLeadProduct)
            .Include(x => x.BtcLeadProduct!.BtcMainProduct2)
            .FirstOrDefaultAsync(x => x.Id == productId, cancellationToken);
    }

    private async Task<BtcLot> FetchLotAsync(
        Guid? lotId,
        Guid? sourceOrder,
        CancellationToken cancellationToken)
    {
        var utcNow = _dateTimeService.UtcNow;
        var firstDay = new DateTime(utcNow.Year, utcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        if (lotId is null)
        {
            return new BtcLot
            {
                BtcLotStartDateSales = firstDay
            };
        }

        var lot = await _dbContext.Lots
            .Where(x => x.Id == lotId)
            .Select(x => new BtcLot
            {
                BtcLotFinishDateSales = x.BtcLotFinishDateSales,
                BtcLotStartDateSales = x.BtcLotStartDateSales
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lot is null)
        {
            return new BtcLot
            {
                BtcLotStartDateSales = firstDay
            };
        }

        if ((lot.BtcLotStartDateSales is null || lot.BtcLotStartDateSales < utcNow) &&
            sourceOrder != DbConst.Orders.Sources.Campaign && sourceOrder != DbConst.Orders.Sources.OnlineShop)
        {
            lot.BtcLotStartDateSales = firstDay;
        }

        return lot;
    }

    private async Task<Guid?> FindSourceOrder(Guid orderId, CancellationToken cancellationToken)
    {
        return await _dbContext.Orders.Where(x => x.Id == orderId).Select(x => x.SourceOrderId).FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<DateTime?> FetchActivityApprovalDateAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Activities
            .Where(x => x.OrderId == orderId &&
                x.BtcActivityResultTypeId.In(
                    DbConst.Activities.Result.Type.InstallmentPaymentContractVerification,
                    DbConst.Activities.Result.Type.PostPaidContractVerification))
            .Select(x => x.BtcDateOfApproval)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<(IEnumerable<DateTime> Dates, string Error)> GetAvailableStartDatesAsync(
        Guid orderId,
        Product? product,
        BtcLot lot,
        CancellationToken cancellationToken)
    {
        var mainProductTypeId = product?.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId;
        var productFormatId = product?.BtcLeadProduct?.BtcFormatProductId;
        var productTypeId = product?.BtcProductTypeId;
        var dateStartInLot = lot.BtcLotStartDateSales!.Value;
        var dateEndInLot = lot.BtcLotFinishDateSales ?? DateTime.MinValue;

        if (mainProductTypeId == DbConst.Products.MainProductTypes.Periodicals)
        {
            if (productFormatId == DbConst.Products.Formats.ElectronicVersion
                && (productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService
                    || productTypeId == DbConst.Products.NomenclatureTypes.Main))
            {
                var error = _localizationStorage.Get("validation.orders.products.start_date_before_lot_start_date");
                var dates = GetAllDays(dateStartInLot, dateEndInLot);
                return (dates, error);
            }

            if ((productFormatId == DbConst.Products.Formats.PrintedVersion
                    || productFormatId == DbConst.Products.Formats.ElectronicVersion)
                && (productTypeId == DbConst.Products.NomenclatureTypes.Prepayment
                    || productTypeId == DbConst.Products.NomenclatureTypes.Alternative
                    || productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService
                    || productTypeId == DbConst.Products.NomenclatureTypes.Main))
            {
                var error = _localizationStorage.Get("validation.orders.products.start_date_first_day_of_month");
                var dates = GetAllFirstDays(dateStartInLot, dateEndInLot);
                return (dates, error);
            }
        }

        if (mainProductTypeId == DbConst.Products.MainProductTypes.HelpSystems
            && productFormatId == DbConst.Products.Formats.ReferenceSystem)
        {
            if (productTypeId == DbConst.Products.NomenclatureTypes.Main ||
                productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService)
            {
                var error = _localizationStorage.Get("validation.orders.products.start_date_before_lot_start_date");
                var dates = GetAllDays(dateStartInLot, dateEndInLot);
                return (dates, error);
            }

            if (productTypeId == DbConst.Products.NomenclatureTypes.Alternative)
            {
                var error = _localizationStorage.Get("validation.orders.products.start_date_first_day_of_month");
                var dates = GetAllFirstDays(dateStartInLot, dateEndInLot);
                return (dates, error);
            }

            return (Enumerable.Empty<DateTime>(), _localizationStorage.Get("validation.orders.products.start_date_invalid"));
        }

        if ((mainProductTypeId == DbConst.Products.MainProductTypes.Schools
            && productFormatId == DbConst.Products.Formats.OnlineSchool
            && productTypeId == DbConst.Products.NomenclatureTypes.SchoolServices)
            || productTypeId == DbConst.Products.NomenclatureTypes.Main
            || productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService
            || productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices)
        {
            var error = _localizationStorage.Get("validation.orders.products.start_date_first_day_of_month");
            var dates = GetAllFirstDays(dateStartInLot, dateEndInLot);
            return (dates, error);
        }

        if ((mainProductTypeId == DbConst.Products.MainProductTypes.Seminars
            && productFormatId == DbConst.Products.Formats.OnlineSeminar)
            || productFormatId == DbConst.Products.Formats.OfflineSeminar
            || productFormatId == DbConst.Products.Formats.OfflineSeminarKyiv
            || (productFormatId == DbConst.Products.Formats.OfflineSeminarUkraine
            && productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices))
        {
            var error = _localizationStorage.Get("validation.orders.products.start_date_equal_lot_start_date");
            return (new[] { dateStartInLot }, error);
        }

        if (mainProductTypeId == DbConst.Products.MainProductTypes.Seminars
            && productFormatId == DbConst.Products.Formats.OnlineSeminarRecording
            && productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices)
        {
            var activityApprovalDate = await FetchActivityApprovalDateAsync(orderId, cancellationToken);
            var error = _localizationStorage.Get("validation.orders.products.start_date_invalid");
            return activityApprovalDate is not null
                ? (new[] { activityApprovalDate.Value }, error)
                : (Enumerable.Empty<DateTime>(), error);
        }

        return (Enumerable.Empty<DateTime>(), _localizationStorage.Get("validation.orders.products.start_date_product_data"));
    }

    private static IEnumerable<DateTime> GetAllFirstDays(DateTime dateStart, DateTime dateEnd)
    {
        var allFirstDays = new List<DateTime>();
        var countMonth = 0;
        var firstDate = new DateTime(dateStart.Year, dateStart.AddMonths(countMonth).Month, 1, 0, 0, 0, DateTimeKind.Utc);
        if (firstDate < dateStart)
        {
            firstDate = firstDate.AddMonths(1);
        }

        var nextDate = firstDate;
        while (nextDate <= dateEnd)
        {
            countMonth++;
            allFirstDays.Add(nextDate);
            nextDate = firstDate.AddMonths(countMonth);
        }

        return allFirstDays;
    }

    private static IEnumerable<DateTime> GetAllDays(DateTime dateStart, DateTime dateEnd)
    {
        var allDaysInTimeSpan = new List<DateTime>();
        var count = 0;
        var startDate = new DateTime(dateStart.Year, dateStart.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(count);
        while (startDate < dateEnd)
        {
            allDaysInTimeSpan.Add(startDate);
            count++;
            startDate = new DateTime(dateStart.Year, dateStart.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(count);
        }

        return allDaysInTimeSpan;
    }

    private DateTime? GetEndDate(Product? product, DateTime startDate, int interval)
    {
        var mainProductTypeId = product?.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId;
        var productFormatId = product?.BtcLeadProduct?.BtcFormatProductId;
        var productTypeId = product?.BtcProductTypeId;

        var numberOfMonthsForSeminars = _sysSettingsService.GetValue<int>(SysSettingsConst.BtcNumberOfMonthsForSeminars);
        if (mainProductTypeId == DbConst.Products.MainProductTypes.Periodicals)
        {
            if (productFormatId == DbConst.Products.Formats.ElectronicVersion
                && (productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService
                    || productTypeId == DbConst.Products.NomenclatureTypes.Main))
            {
                return startDate.AddMonths(interval).AddDays(-1);
            }

            if ((productFormatId == DbConst.Products.Formats.PrintedVersion
                    || productFormatId == DbConst.Products.Formats.ElectronicVersion)
                && (productTypeId == DbConst.Products.NomenclatureTypes.Prepayment
                    || productTypeId == DbConst.Products.NomenclatureTypes.Alternative
                    || productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService
                    || productTypeId == DbConst.Products.NomenclatureTypes.Main))
            {
                return GetLastDayInMonth(startDate.AddMonths(interval - 1));
            }
        }

        if (mainProductTypeId == DbConst.Products.MainProductTypes.HelpSystems
            && productFormatId == DbConst.Products.Formats.ReferenceSystem)
        {
            if (productTypeId == DbConst.Products.NomenclatureTypes.Main
                || productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService)
            {
                return startDate.AddMonths(interval).AddDays(-1);
            }

            if (productTypeId == DbConst.Products.NomenclatureTypes.Alternative)
            {
                return GetLastDayInMonth(startDate.AddMonths(interval - 1));
            }

            return null;
        }

        if (mainProductTypeId == DbConst.Products.MainProductTypes.Schools
            && productFormatId == DbConst.Products.Formats.OnlineSchool
            && (productTypeId == DbConst.Products.NomenclatureTypes.SchoolServices
                || productTypeId == DbConst.Products.NomenclatureTypes.Main
                || productTypeId == DbConst.Products.NomenclatureTypes.AlternativeService
                || productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices))
        {
            return GetLastDayInMonth(startDate.AddMonths(interval - 1));
        }

        if (mainProductTypeId == DbConst.Products.MainProductTypes.Seminars
            && (productFormatId == DbConst.Products.Formats.OnlineSeminar
                || productFormatId == DbConst.Products.Formats.OfflineSeminar
                || productFormatId == DbConst.Products.Formats.OfflineSeminarKyiv
                || productFormatId == DbConst.Products.Formats.OfflineSeminarUkraine)
            && productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices)
        {
            return startDate.AddMonths(numberOfMonthsForSeminars);
        }

        if (mainProductTypeId == DbConst.Products.MainProductTypes.Seminars
            && productFormatId == DbConst.Products.Formats.OnlineSeminarRecording
            && productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices)
        {
            return startDate.AddMonths(numberOfMonthsForSeminars);
        }

        return null;
    }

    private static DateTime GetLastDayInMonth(DateTime newDate)
    {
        var days = DateTime.DaysInMonth(newDate.Year, newDate.Month) - newDate.Day;
        var endDate = new DateTime(newDate.Year, newDate.Month, newDate.AddDays(days).Day, 0, 0, 0, DateTimeKind.Utc);
        return endDate;
    }
}
