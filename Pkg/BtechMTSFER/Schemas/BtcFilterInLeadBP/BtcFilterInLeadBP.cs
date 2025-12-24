using System;
using System.Collections.Generic;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Messaging.Common;

public static class BtcFilterInLeadBP
{
    private static readonly Dictionary<string, Guid> LicenseStage = new Dictionary<string, Guid>
    {
        {"Переданий", new Guid("00b00095-1bdf-45e2-8e6b-f54633f8d379")},
        {"Активований", new Guid("42297a46-4e71-465f-8124-804f1a8d583d")},
    };
	
    public static CompositeObjectList<CompositeObject> SetLicensesIdInCollection(
        Guid mainProductTypeId,
        Guid productFormatTypeId,
        bool renewalUKD,
        Guid licenseTypeId,
        DateTime startDate,
        DateTime endDate,
        UserConnection userConnection)
    {
        var comp = new CompositeObjectList<CompositeObject>();

        var selectContacts = new Select(userConnection)
            .Column("BtcLicenses", "Id")
            .Column("BtcLicenses", "BtcUcdContactId")
            .From("BtcLicenses")
                .Join(JoinType.LeftOuter, "Product").As("Product1").On("BtcLicenses", "BtcUcdProductId").IsEqual("Product1", "Id")
                .Join(JoinType.LeftOuter, "Product").As("Product2").On("Product1", "BtcMainProduct2Id").IsEqual("Product2", "Id")
            .Where("BtcRenewalUKDBoolean").IsEqual(Column.Parameter(renewalUKD))
            .And("BtcUcdTypeId").IsEqual(Column.Parameter(licenseTypeId))
            .And("BtcFinshDate").IsGreaterOrEqual(Column.Parameter(startDate))
            .And("BtcFinshDate").IsLessOrEqual(Column.Parameter(endDate))
            .And("Product2", "BtcMainProductTypeId").IsEqual(Column.Parameter(mainProductTypeId))
            .And("Product1", "BtcFormatProductId").IsEqual(Column.Parameter(productFormatTypeId))
            .And()
            .OpenBlock("BtcUKDStageId").IsEqual(Column.Parameter(LicenseStage["Активований"]))
            .Or("BtcUKDStageId").IsEqual(Column.Parameter(LicenseStage["Переданий"]))
            .CloseBlock()
            as Select;
        using (var dbExecutor = userConnection.EnsureDBConnection())
        {
            using (var reader = selectContacts.ExecuteReader(dbExecutor))
            {
                while (reader.Read())
                {
                    var licensesId = reader.GetValue<Guid>("Id");
                    var contactInLicensesId = reader.GetValue<Guid>("BtcUcdContactId");
                    if (licensesId != default && contactInLicensesId != default)
                    {
                        comp.Add(new CompositeObject(new Dictionary<string, object> {{ "LicenseId", licensesId }}));
                    }
                }
            }
        }

        return comp;
    }
}
