using System.Collections.Generic;
using System;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using System.Linq;
using System.Text;

namespace Terrasoft.Configuration.Edenlab.Macros
{
    public class SiteUrlMacro : IMacrosInvokable
    {
        public UserConnection UserConnection { get; set; }

        public virtual string GetMacrosValue(object arguments) =>
            Core.Configuration.SysSettings.GetValue(UserConnection, "SiteUrl", string.Empty);
    }

    public class GetUKDProductNameFromCaseMacros : IMacrosInvokable
    {
        public UserConnection UserConnection { get; set; }

        public virtual string GetMacrosValue(object arguments)
        {
            try
            {
                var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Case");
                var productNameColumn = esq.AddColumn("BtcOrder.[OrderProduct:Order:Id].BtcUKDWithLink.BtcUcdProduct.Name").Name;
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", GetCaseId(arguments)));
                return esq.GetEntityCollection(UserConnection).FirstOrDefault().GetTypedColumnValue<string>(productNameColumn);
            }
            catch
            {
                return string.Empty;
            }
        }

        protected virtual Guid GetCaseId(object argument)
        {
            return argument is KeyValuePair<string, Guid> recordArgument ? recordArgument.Value : Guid.Empty;
        }
    }

    public class GetUKDActivitedByNameFromCaseMacros : IMacrosInvokable
    {
        public UserConnection UserConnection { get; set; }

        public virtual string GetMacrosValue(object arguments)
        {
            try
            {
                var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Case");
                var contactGivenNameColumn = esq.AddColumn("BtcOrder.[OrderProduct:Order:Id].BtcUKDWithLink.BtcLookup1.GivenName").Name;
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", GetCaseId(arguments)));
                return esq.GetEntityCollection(UserConnection).FirstOrDefault().GetTypedColumnValue<string>(contactGivenNameColumn);
            }
            catch
            {
                return string.Empty;
            }
        }

        protected virtual Guid GetCaseId(object argument)
        {
            return argument is KeyValuePair<string, Guid> recordArgument ? recordArgument.Value : Guid.Empty;
        }
    }

    public class GetUKDProductURLFromCaseMacros : IMacrosInvokable
    {
        public UserConnection UserConnection { get; set; }

        public virtual string GetMacrosValue(object arguments)
        {
            try
            {
                var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Case");
                var productURLColumn = esq.AddColumn("BtcOrder.[OrderProduct:Order:Id].BtcUKDWithLink.BtcUcdProduct.URL").Name;
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", GetCaseId(arguments)));
                return esq.GetEntityCollection(UserConnection).FirstOrDefault().GetTypedColumnValue<string>(productURLColumn);
            }
            catch
            {
                return string.Empty;
            }
        }

        protected virtual Guid GetCaseId(object argument)
        {
            return argument is KeyValuePair<string, Guid> recordArgument ? recordArgument.Value : Guid.Empty;
        }
    }

    public class GetUKDEmailActiveFromCaseMacros : IMacrosInvokable
    {
        public UserConnection UserConnection { get; set; }

        public virtual string GetMacrosValue(object arguments)
        {
            try
            {
                var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Case");
                var productURLColumn = esq.AddColumn("BtcOrder.[OrderProduct:Order:Id].BtcUKDWithLink.BtcEmailActive").Name;
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", GetCaseId(arguments)));
                return esq.GetEntityCollection(UserConnection).FirstOrDefault().GetTypedColumnValue<string>(productURLColumn);
            }
            catch
            {
                return string.Empty;
            }
        }

        protected virtual Guid GetCaseId(object argument)
        {
            return argument is KeyValuePair<string, Guid> recordArgument ? recordArgument.Value : Guid.Empty;
        }
    }
    
    public class GetOrderDocumentLinksMacros : IMacrosInvokable
    {
        public UserConnection UserConnection { get; set; }

        public string GetMacrosValue(object arguments)
        {
            try
            {
                var linkTypeId = new Guid("539bc2f8-0ee0-df11-971b-001d60e938c6"); //FileType - Link
                var pdfExtensionId = new Guid("1f745387-35d3-43d0-a7d0-fe32bb953228"); // Extension - Pdf
                var foundingDocumentText = "З нашими установчими документами можете ознайомитися тут.";

                var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "DocumentFile");
                esq.AddColumn("Document.Number");
                esq.AddColumn("Name");
                esq.AddColumn("EdlFileExtension.Name").Name = "Extension";
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Document.Order", GetOrderId(arguments)));
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Type", linkTypeId));
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "EdlFileExtension", pdfExtensionId));
                var documentLinks = esq.GetEntityCollection(UserConnection);

                var htmlBuilder = new StringBuilder("<ul>");

                foreach (var entity in documentLinks)
                {
                    var link = entity.GetTypedColumnValue<string>("Name");
                    var fileName = $"{entity.GetTypedColumnValue<string>("Document_Number")}.{entity.GetTypedColumnValue<string>("Extension")}";
                    htmlBuilder.Append($"<li><a href=\"{link}\">{fileName}</a></li>");
                }

                var foundingDocumentLink = GetAccountFoundingDocumentLink(GetOrderId(arguments));

                if(!string.IsNullOrEmpty(foundingDocumentLink))
                {
                    htmlBuilder.Append($"<li><a href=\"{foundingDocumentLink}\">{foundingDocumentText}</a></li>");
                }

                htmlBuilder.Append("</ul>");

                return htmlBuilder.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }

        private string GetAccountFoundingDocumentLink(Guid orderId)
        {
            var ourCompanyTypeId = "57412fad-53e6-df11-971b-001d60e938c6"; // Our company

            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Account");
            esq.AddColumn("Web");
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Type", ourCompanyTypeId));
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "[Order:BtcOrganization].Id", orderId));
            esq.Filters.Add(esq.CreateIsNotNullFilter("Web"));
            var foundingDocument = esq.GetEntityCollection(UserConnection);

            return foundingDocument.FirstOrDefault()?.GetTypedColumnValue<string>("Web");
        }

        private Guid GetOrderId(object argument)
        {
            return argument is KeyValuePair<string, Guid> recordArgument ? recordArgument.Value : Guid.Empty;
        }
    }
}
