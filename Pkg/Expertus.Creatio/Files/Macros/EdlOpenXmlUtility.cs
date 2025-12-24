using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Terrasoft.Configuration.ReportService;
using Terrasoft.Core;

namespace Expertus.Creatio.Macros
{
    public class EdlOpenXmlUtility : BaseOpenXmlUtility
    {

        #region Fields: Private

        UserConnection userConnection;

        #endregion

        #region Constructors: Public

        public EdlOpenXmlUtility(UserConnection userConnection)
        {
            this.userConnection = userConnection;
        }

        #endregion

        #region Methods: Internal

        internal Collection<string> GetMergeFieldName(WordprocessingDocument docx)
        {
            Collection<string> dic = new Collection<string>();
            ConvertFieldCodes(docx.MainDocumentPart.Document, false, new Dictionary<string, DataValue>());
            foreach (var field in docx.MainDocumentPart.Document.Descendants<SimpleField>())
            {
                string fieldname = WordFieldUtility.GetFieldName(field);
                if (!string.IsNullOrEmpty(fieldname) && !dic.Contains(fieldname))
                {
                    dic.Add(fieldname);
                }
            }
            foreach (FooterPart fpart in docx.MainDocumentPart.FooterParts)
            {
                ConvertFieldCodes(fpart.Footer, false, new Dictionary<string, DataValue>());
                foreach (var field in fpart.Footer.Descendants<SimpleField>())
                {
                    string fieldname = WordFieldUtility.GetFieldName(field);
                    if (!string.IsNullOrEmpty(fieldname) && !dic.Contains(fieldname))
                    {
                        dic.Add(fieldname);
                    }
                }
            }
            foreach (HeaderPart hpart in docx.MainDocumentPart.HeaderParts)
            {
                ConvertFieldCodes(hpart.Header, false, new Dictionary<string, DataValue>());
                foreach (var field in hpart.Header.Descendants<SimpleField>())
                {
                    string fieldname = WordFieldUtility.GetFieldName(field);
                    if (!string.IsNullOrEmpty(fieldname) && !dic.Contains(fieldname))
                    {
                        dic.Add(fieldname);
                    }
                }
            }
            Dictionary<string, PictureData> picturesData =
                WordFieldUtility.GetPicturesData(docx.MainDocumentPart.Document);
            foreach (var pictureData in picturesData)
            {
                if (!dic.Contains(pictureData.Value.FieldName))
                {
                    dic.Add(pictureData.Value.FieldName);
                }
            }
            return dic;
        }

        [Obsolete("7.15.0")]
        internal Collection<string> GetMergeFieldName(byte[] data)
        {
            Collection<string> dic = new Collection<string>();
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(data, 0, data.Length);
                using (WordprocessingDocument docx = WordprocessingDocument.Open(stream, true))
                {
                    ConvertFieldCodes(docx.MainDocumentPart.Document, false, new Dictionary<string, DataValue>());
                    foreach (var field in docx.MainDocumentPart.Document.Descendants<SimpleField>())
                    {
                        string fieldname = WordFieldUtility.GetFieldName(field);
                        if (!string.IsNullOrEmpty(fieldname) && !dic.Contains(fieldname))
                        {
                            dic.Add(fieldname);
                        }
                    }
                    foreach (FooterPart fpart in docx.MainDocumentPart.FooterParts)
                    {
                        ConvertFieldCodes(fpart.Footer, false, new Dictionary<string, DataValue>());
                        foreach (var field in fpart.Footer.Descendants<SimpleField>())
                        {
                            string fieldname = WordFieldUtility.GetFieldName(field);
                            if (!string.IsNullOrEmpty(fieldname) && !dic.Contains(fieldname))
                            {
                                dic.Add(fieldname);
                            }
                        }
                    }
                    foreach (HeaderPart hpart in docx.MainDocumentPart.HeaderParts)
                    {
                        ConvertFieldCodes(hpart.Header, false, new Dictionary<string, DataValue>());
                        foreach (var field in hpart.Header.Descendants<SimpleField>())
                        {
                            string fieldname = WordFieldUtility.GetFieldName(field);
                            if (!string.IsNullOrEmpty(fieldname) && !dic.Contains(fieldname))
                            {
                                dic.Add(fieldname);
                            }
                        }
                    }
                    Dictionary<string, PictureData> picturesData =
                        WordFieldUtility.GetPicturesData(docx.MainDocumentPart.Document);
                    foreach (var pictureData in picturesData)
                    {
                        if (!dic.Contains(pictureData.Value.FieldName))
                        {
                            dic.Add(pictureData.Value.FieldName);
                        }
                    }
                }
            }
            return dic;
        }

        internal WordprocessingDocument GetWordReport(WordprocessingDocument docx, Dictionary<string, DataValue> values)
        {
            ConvertFieldCodes(docx.MainDocumentPart.Document, true, values);
            var config = new ReportConfig(userConnection);
            WordFieldUtility.FillWordFieldsInElement(values, docx.MainDocumentPart.Document, docx.MainDocumentPart, config);
            docx.MainDocumentPart.Document.Save();
            foreach (HeaderPart hpart in docx.MainDocumentPart.HeaderParts)
            {
                ConvertFieldCodes(hpart.Header, false, new Dictionary<string, DataValue>());
                WordFieldUtility.FillWordFieldsInElement(values, hpart.Header, docx.MainDocumentPart, config);
                hpart.Header.Save();
            }
            foreach (FooterPart fpart in docx.MainDocumentPart.FooterParts)
            {
                ConvertFieldCodes(fpart.Footer, false, new Dictionary<string, DataValue>());
                WordFieldUtility.FillWordFieldsInElement(values, fpart.Footer, docx.MainDocumentPart, config);
                fpart.Footer.Save();
            }
            docx.MainDocumentPart.Document.Save();
            return docx;
        }

        [Obsolete("7.15.0")]
        internal byte[] GetWordReport(byte[] data, Dictionary<string, DataValue> values)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                stream.Write(data, 0, data.Length);
                using (WordprocessingDocument docx = WordprocessingDocument.Open(stream, true))
                {
                    ConvertFieldCodes(docx.MainDocumentPart.Document, true, values);
                    var config = new ReportConfig(userConnection);
                    WordFieldUtility.FillWordFieldsInElement(values, docx.MainDocumentPart.Document,
                        docx.MainDocumentPart, config);
                    docx.MainDocumentPart.Document.Save();
                    foreach (HeaderPart hpart in docx.MainDocumentPart.HeaderParts)
                    {
                        ConvertFieldCodes(hpart.Header, false, new Dictionary<string, DataValue>());
                        WordFieldUtility.FillWordFieldsInElement(values, hpart.Header, docx.MainDocumentPart, config);
                        hpart.Header.Save();
                    }
                    foreach (FooterPart fpart in docx.MainDocumentPart.FooterParts)
                    {
                        ConvertFieldCodes(fpart.Footer, false, new Dictionary<string, DataValue>());
                        WordFieldUtility.FillWordFieldsInElement(values, fpart.Footer, docx.MainDocumentPart, config);
                        fpart.Footer.Save();
                    }
                    docx.MainDocumentPart.Document.Save();
                    docx.Close();
                }
                stream.Seek(0, SeekOrigin.Begin);
                byte[] dataArray = stream.ToArray();
                return dataArray;
            }
        }

        #endregion
    }
}
