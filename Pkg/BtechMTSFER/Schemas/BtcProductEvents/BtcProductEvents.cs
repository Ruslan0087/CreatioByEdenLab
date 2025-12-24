using Btech.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;

namespace Terrasoft.Configuration
{
    [EntityEventListener(SchemaName = "Product")]
    public class BtcProductEvents : BaseEntityEventListener
    {
        public override void OnInserting(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;
            var categoryId = entity.GetTypedColumnValue<Guid>("CategoryId");

            if (categoryId == new Guid("7229bf8d-54c3-4a72-b42f-603da45f05e3")/*Версия продукта*/)
            {
                CheckProductVersionCode(entity);
            }
        }

        public override void OnSaving(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;

            CheckChangeColumn(entity);
        }

        public override void OnSaved(object sender, EntityAfterEventArgs e)
        {
            var entity = (Entity)sender;

            if (e.ModifiedColumnValues.Any(x => x.Name == "BtcGuid1C"))
            {
                var guid1C = entity.GetTypedColumnValue<string>("BtcGuid1C");
                if (!string.IsNullOrWhiteSpace(guid1C))
                {
                    var baseProductUnit = BtcEntityHelperBase.GetEntity("ProductUnit",
                        new Dictionary<string, object>
                        {
                            {"Product", entity.PrimaryColumnValue},
                            {"IsBase", true}
                        }, entity.UserConnection);
                    if (baseProductUnit != null)
                    {
                        Btech.BtcShapingHelper.SetTo1CV2(
                            baseProductUnit.PrimaryColumnValue,
                            new Guid("ba3c8f7f-3ca1-4651-916e-d563d0b6ce0d"),
                            entity.UserConnection);
                    }
                }
            }
        }

        private void CheckProductVersionCode(Entity entity)
        {
            var currentVersionCode = entity.GetTypedColumnValue<string>("Code");
            if (string.IsNullOrWhiteSpace(currentVersionCode))
            {
                entity.SetColumnValue("Code", GenerateProductVersionCode(entity));
            }
            else
            {
                var products = BtcEntityHelperBase.GetEntities("Product",
                    new Dictionary<string, object>()
                    {
                        {"Code", currentVersionCode}
                    }, entity.UserConnection);
                if (products.Count > 0)
                {
                    entity.SetColumnValue("Code", GenerateProductVersionCode(entity));
                }
                else
                {
                    if (int.TryParse(currentVersionCode, out var parseCode))
                    {
                        if (parseCode > Btech.BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcLastProductVersionCode", entity.UserConnection))
                        {
                            Btech.BtcSysSettingsHelper.SetSysSettingsValue("BtcLastProductVersionCode", parseCode, entity.UserConnection);
                        }
                    }
                    else
                    {
                        throw new Exception("Код продукта повинен бути тільки числовим значенням. Перевірте правильність введеного коду.");
                    }
                }
            }
        }

        private int GenerateProductVersionCode(Entity entity)
        {
            var lastCode = Btech.BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcLastProductVersionCode", entity.UserConnection) + 1;
            while (!CheckProductWhithCode(lastCode, entity.UserConnection))
            {
                lastCode++;
            }
            Btech.BtcSysSettingsHelper.SetSysSettingsValue("BtcLastProductVersionCode", lastCode, entity.UserConnection);
            return lastCode;
        }

        private bool CheckProductWhithCode(int code, UserConnection userConnection)
        {
            return BtcEntityHelperBase.GetEntities("Product",
                new Dictionary<string, object>()
                {
                    {"Code", code.ToString()},
                    {"Category", new Guid("7229bf8d-54c3-4a72-b42f-603da45f05e3")/*Версия продукта*/}
                }, userConnection).IsEmpty();
        }

        public virtual void CheckChangeColumn(Entity entity)
        {
            var changedColumns = entity.GetChangedColumnValues();

            var productTypeIdFor1C = entity.GetTypedColumnValue<string>("BtcProductTypeIdFor1C");
            if (entity.GetChangedColumnValues().Any(x => x.Name == "BtcProductTypeId") || string.IsNullOrWhiteSpace(productTypeIdFor1C))
            {
                var productTypeId = entity.GetTypedColumnValue<Guid>("BtcProductTypeId");
                if (productTypeId != default)
                {
                    if (productTypeId == new Guid("ad4e17b2-b70b-4ad6-9ef9-0c710b40da5c"))//Семінари
                    {
                        var versionId = entity.GetTypedColumnValue<Guid>("BtcLeadProductId");
                        if (versionId != default)
                        {
                            var versionEntity = BtcEntityHelperBase.GetEntity("Product", versionId, entity.UserConnection);
                            if (versionEntity != null && versionEntity.GetTypedColumnValue<Guid>("BtcFormatProductId") == new Guid("f30dd985-16ca-4521-b402-de4acf611a34"))//Формат Онлайн-школа
                            {
                                entity.SetColumnValue("BtcProductTypeIdFor1C", "95f5ebfe-8eca-11e9-8151-180373f4add8");//Школа
                            }
                            else if (versionEntity != null && versionEntity.GetTypedColumnValue<Guid>("BtcFormatProductId") != new Guid("f30dd985-16ca-4521-b402-de4acf611a34"))
                            {
                                entity.SetColumnValue("BtcProductTypeIdFor1C", "717a76a4-fd6a-11df-98bf-003048dcc100");//Семінари
                            }
                        }
                    }
                    else
                    {
                        var productTypeEntity = BtcEntityHelperBase.GetEntity("BtcProductType2Look", productTypeId, entity.UserConnection);
                        if (productTypeEntity != null)
                        {
                            entity.SetColumnValue("BtcProductTypeIdFor1C", productTypeEntity.GetTypedColumnValue<string>("BtcGuid1C"));//Значення у відповідності довіднику
                        }
                    }
                }
                else
                {
                    entity.SetColumnValue("BtcProductTypeIdFor1C", null);
                }
            }
            if (entity.GetChangedColumnValues().Any(x => x.Name == "Id"))
            {
                return;
            }
            if (changedColumns.Any(x => x.Name == "UnitId" || x.Name == "BtcVATId" || x.Name == "Code"))
            {
                SetColumnInLotProduct(entity);
            }
        }

        private void SetColumnInLotProduct(Entity entity)
        {
            var lotProduct = BtcEntityHelperBase.GetEntities("BtcMainDial",
                new Dictionary<string, object>()
                {
                    {"BtcNomenclature", entity.GetTypedColumnValue<Guid>("Id")}
                }, entity.UserConnection);

            foreach (var product in lotProduct)
            {
                if (entity.GetTypedColumnValue<Guid>("UnitId") != Guid.Empty)
                    product.SetColumnValue("BtcLotUnitId", entity.GetTypedColumnValue<Guid>("UnitId"));
                if (entity.GetTypedColumnValue<Guid>("BtcVATId") != Guid.Empty)
                    product.SetColumnValue("BtcPDVId", entity.GetTypedColumnValue<Guid>("BtcVATId"));
                product.Save();
            }
        }
    }
}
