namespace Btech
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using Terrasoft.Core;
    using Terrasoft.Core.Entities;
    using Btech.Base.Entities;

    public static class BtcNumerationHelper
    {
        /// <summary>
        /// Set numeration for detail. Use OnInserting.
        /// </summary>
        /// <param name="entityName">This parameter for entity name.</param>
        /// <param name="numerationColumnName">Сolumn in which you need to write the number.</param>
        /// <param name="linkingObjectName">Column name linking to the object.</param>
        /// <param name="linkingObjectNameId">Column name with Id linking to the object.</param>
        public static void SetSequentialDetailNumber(UserConnection userConnection, Entity entity, string entityName,
            string numerationColumnName, string linkingObjectName, string linkingObjectNameId)
        {
            if (entity.GetTypedColumnValue<int>(numerationColumnName) == 0)
            {
                var mainObjectId = entity.GetTypedColumnValue<Guid>(linkingObjectNameId);
                var entities = BtcEntityHelperBase.GetEntities(entityName, 
                    new Dictionary<string, object> { { linkingObjectName, mainObjectId } }, userConnection);
                int numeration = entities.Count() + 1;
                entity.SetColumnValue(numerationColumnName, numeration);
            }

        }

        /// <summary>
        /// Update numeration for detail. Use OnDeleted.
        /// </summary>
        /// <param name="entityName">This parameter for entity name.</param>
        /// <param name="numerationColumnName">Сolumn in which you need to write the number.</param>
        /// <param name="linkingObjectName">Column name linking to the object.</param>
        /// <param name="linkingObjectNameId">Column name with Id linking to the object.</param>
        public static void RecalculateSequentialDetailNumber(UserConnection userConnection, Entity entity, 
            string entityName, string numerationColumnName, string linkingObjectName, string linkingObjectNameId)
        {
            var mainObjectId = entity.GetTypedColumnValue<Guid>(linkingObjectNameId);
            var entities = BtcEntityHelperBase.GetEntities(entityName, 
                new Dictionary<string, object> { { linkingObjectName, mainObjectId } }, userConnection)
                .OrderBy(x => x.GetTypedColumnValue<int>(numerationColumnName));
            var numeration = 1;
            foreach (var orderProduct in entities)
            {
                orderProduct.SetColumnValue(numerationColumnName, numeration);
                orderProduct.Save(false);
                numeration++;
            }
        }
    }
}