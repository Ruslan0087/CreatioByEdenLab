using Btech.Base.Entities;
using Common.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.Entities;

namespace Btech.MTSFER.ID3
{
    public class BtcMTSFERID3Helper
    {
        public static BtcMTSFERID3Helper GetInstance(UserConnection userConnection)
        {
            return new BtcMTSFERID3Helper(userConnection);
        }

        public UserConnection UserConnection { get; }

        public BtcMTSFERID3Helper(UserConnection userConnection)
        {
            UserConnection = userConnection;
        }

        public BtcMTSFERID3GetOrCreateUserResult GetOrCreateUser(
            string email,
            string surname,
            string givenName,
            string middleName,
            string birthDate,
            string mobilePhone,
            string company,
            string jobCode)
        {
            var logger = LogManager.GetLogger("GetOrCreateUser");
            var res = new BtcMTSFERID3GetOrCreateUserResult { Success = true };
            var totalStopWatch = Stopwatch.StartNew();
            try
            {
                logger.Warn($"Start GetOrCreateUser. Email: {email}");
                var stepStopWatch = Stopwatch.StartNew();
                var user = BtcEntityHelperBase.GetEntity("Contact", new Dictionary<string, object> { { "Email", email } }, UserConnection);

                logger.Warn($"Fetched contact entity. Email: {email}, duration: {stepStopWatch.ElapsedMilliseconds} ms");

                var accountId = null as object;
                var isNew = 0;
                if (!string.IsNullOrWhiteSpace(company))
                {
                    stepStopWatch.Restart();
                    logger.Warn($"Checking account: {company}, for email: {email}");
                    var account = BtcEntityHelperBase.GetEntity("Account", new Dictionary<string, object> { { "Name", company } }, UserConnection);

                    logger.Warn($"Fetched account entity. Email: {email}, duration: {stepStopWatch.ElapsedMilliseconds} ms");

                    if (account == null)
                    {
                        stepStopWatch.Restart();
                        logger.Warn($"Creating new account: {company}, for email: {email}");
                        account = BtcEntityHelperBase.CreateEntity("Account", UserConnection);
                        account.SetColumnValue("Name", company);
                        account.Save(false);

                        logger.Warn($"Created and saved account. Email: {email}, duration: {stepStopWatch.ElapsedMilliseconds} ms");
                    }
                    accountId = account.PrimaryColumnValue;
                }
                if (user == null)
                {
                    stepStopWatch.Restart();
                    logger.Warn($"Creating new contact for email: {email}");
                    user = BtcEntityHelperBase.CreateEntity("Contact", UserConnection);
                    user.SetColumnValue("Email", email);
                    user.SetColumnValue("BtcEmailVerification", email);
                    user.SetColumnValue("Surname", surname);
                    user.SetColumnValue("GivenName", givenName);
                    user.SetColumnValue("MiddleName", middleName);
                    object birthDateObject = null;
                    if (DateTime.TryParse(birthDate, null, DateTimeStyles.RoundtripKind, out var birthDateDate))
                    {
                        birthDateObject = birthDateDate;
                    }
                    user.SetColumnValue("BirthDate", birthDateObject);
                    user.SetColumnValue("MobilePhone", mobilePhone);
                    if (accountId != null)
                    {
                        user.SetColumnValue("AccountId", accountId);
                    }
                    isNew = 1;

                    logger.Warn($"Created and filled Contact entity. Email: {email}, duration: {stepStopWatch.ElapsedMilliseconds} ms");
                }
                else
                {
                    logger.Warn($"Found existing contact for email: {email}");
                }

                if (!string.IsNullOrEmpty(jobCode))
                {
                    stepStopWatch.Restart();
                    logger.Warn($"Checking job with JobCode: {jobCode} for email: {email}");
                    var job = BtcEntityHelperBase.GetEntity(
                        "Job",
                        new Dictionary<string, object> { { "BtcJobId3", jobCode } },
                        new List<string> { "Id", "Name", "BtcJobId3" },
                        UserConnection);

                    logger.Warn($"Fetched Job entity. Email: {email}, duration: {stepStopWatch.ElapsedMilliseconds} ms");

                    if (job != null)
                    {
                        stepStopWatch.Restart();
                        logger.Warn($"Assigning job to user for email: {email}");

                        user.SetColumnValue("JobId", job.PrimaryColumnValue);
                        var jobTitle = user.GetTypedColumnValue<string>("JobTitle");
                        user.SetColumnValue("JobTitle", string.IsNullOrEmpty(jobTitle) ? jobTitle : job.PrimaryDisplayColumnValue);
                        user.SetColumnValue("BtcJobId3", jobCode);

                        logger.Warn($"Assigned job fields to contact. Email: {email}, duration: {stepStopWatch.ElapsedMilliseconds} ms");
                    }
                }

                stepStopWatch.Restart();
                user.SetColumnValue("BtcCreatedInID3", true);
                user.Save(false);

                stepStopWatch.Stop();
                logger.Warn($"Set BtcCreatedInID3. Email: {email}. Duration: {stepStopWatch.ElapsedMilliseconds} ms");

                res.ContactId = user.PrimaryColumnValue.ToString();
                res.UserID = user.GetTypedColumnValue<string>("BtcBitrixId");
                res.UpdateDate = user.GetTypedColumnValue<DateTime>("ModifiedOn").ToString("o");
                res.LastName = user.GetTypedColumnValue<string>("Surname");
                res.FirstName = user.GetTypedColumnValue<string>("GivenName");
                res.Email = user.GetTypedColumnValue<string>("Email");
                res.IsNew = isNew;

                logger.Warn($"GetOrCreateUser finished successfully for email: {email}");
                logger.Warn($"GetOrCreateUser response: UserId: {res.UserID}, LastName: {res.LastName}, FirstName: {res.FirstName}, Email: {res.Email}");
                return res;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Error__BtcMTSFERID3Helper_GetOrCreateUser", ex);
                res = new BtcMTSFERID3GetOrCreateUserResult { Success = false, Error = ex.Message };
            }
            finally
            {
                totalStopWatch.Stop();
                logger.Warn($"GerOrCreateUser finished for email: {email}, total duration: {totalStopWatch.ElapsedMilliseconds} ms");
            }
            return res;
        }

        public BtcMTSFERID3BaseResult VerifyEmailChange(string userId)
        {
			var res = new BtcMTSFERID3BaseResult { Success = true };
            try
            {
                var user = BtcEntityHelperBase.GetEntity("Contact", new Dictionary<string, object> { { "BtcBitrixId", userId } }, UserConnection);
                if (user == null)
                {
                    return new BtcMTSFERID3BaseResult { Success = false, Error = "Користувач не знайдений" };
                }
                if (string.IsNullOrWhiteSpace(user.GetTypedColumnValue<string>("BtcEmailVerification")))
                {
                    return new BtcMTSFERID3BaseResult { Success = false, Error = "Пошта для верифікації не знайдена" };
                }
                user.SetColumnValue("BtcEmailVerified", true);
                user.SetColumnValue("Email", user.GetColumnValue("BtcEmailVerification"));
                user.SetColumnValue("BtcEmailVerification", "");
                user.Save();

                return res;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Error__BtcMTSFERID3Helper_VerifyEmailChange", ex);
                res = new BtcMTSFERID3BaseResult { Success = false, Error = ex.Message };
            }
            return res;
        }

        public BtcMTSFERID3GetLicenseResult GetUserLicense(string UserId, string ProductId, string BtcUcdType)
        {
            var logger = LogManager.GetLogger("GetUserLicense");
            var res = new BtcMTSFERID3GetLicenseResult { Success = true };
            var stopWatch = Stopwatch.StartNew();
            try
            {
                logger.Warn($"Start GetUserLicense. UserId: {UserId}, ProductId: {ProductId}, BtcUcdType: {BtcUcdType}");
                var user = BtcEntityHelperBase.GetEntity("Contact", new Dictionary<string, object> { { "BtcBitrixId", UserId } }, UserConnection);
                if (user == null)
                {
                    logger.Warn($"User is null, UserId: {UserId}, ProductId: {ProductId}, BtcUcdType: {BtcUcdType}");
                    return new BtcMTSFERID3GetLicenseResult { Success = false, Error = "Користувач не знайдений" };
                }

                var (notOverLimit, license, ukdTypeName) = MakeLicense(user, ProductId, BtcUcdType);
                if (!notOverLimit)
                {
                    logger.Warn($"Over limit for license, UserId: {UserId}, ProductId: {ProductId}, BtcUcdType: {BtcUcdType}, License{license}");
                    return new BtcMTSFERID3GetLicenseResult { Success = false, Error = $"Перевищений ліміт на видачу УКД з видом { ukdTypeName }" };
                }

                logger.Warn($"License created successfully. UserId:{UserId}, ProductId: {ProductId}, BtcUcdType: {BtcUcdType}, License{license}");
                res.UserID = UserId;
                res.ProductID = ProductId;
                res.Code = license.GetTypedColumnValue<string>("BtcUcdNumber");
                res.DateStart = license.GetTypedColumnValue<DateTime>("BtcUcdStartDate").ToString("o");
                res.DateEnd = license.GetTypedColumnValue<DateTime>("BtcFinshDate").ToString("o");
                res.CreateDate = license.GetTypedColumnValue<DateTime>("CreatedOn").ToString("o");
                res.BtcUcdType = license.GetTypedColumnValue<string>("BtcUcdTypeId");
                logger.Warn($"GetOrCreateUser response: UserId: {res.UserID}, Code: {res.Code}, BtcUcdType: {res.BtcUcdType}");
                return res;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Error__BtcMTSFERID3Helper_GetUserLicense", ex);
                res = new BtcMTSFERID3GetLicenseResult { Success = false, Error = ex.Message };
            }
            finally
            {
                stopWatch.Stop();
                logger.Warn($"GetUserLicense finished. UserId: {UserId}, ProductId: {ProductId}, BtcUcdType: {BtcUcdType}. Duration: {stopWatch.ElapsedMilliseconds} ms");
            }
            return res;
        }

        public BtcMTSFERID3BaseResult SetLicenseLink(string code, string link)
        {
            var res = new BtcMTSFERID3BaseResult { Success = true };
            try
            {
                var license = BtcEntityHelperBase.GetEntity("BtcLicenses", new Dictionary<string, object> { { "BtcUcdNumber", code } }, UserConnection);
                if (license == null)
                {
                    return new BtcMTSFERID3BaseResult { Success = false, Error = "УКД з даним кодом не знайдено" };
                }
                license.SetColumnValue("BtcUcdLink", link);
                license.Save(false);
                return res;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Error__BtcMTSFERID3Helper_SetLicenseLink", ex);
                res = new BtcMTSFERID3BaseResult { Success = false, Error = ex.Message };
            }
            return res;
        }

        public BtcMTSFERID3BaseResult ActivateLicense(string userId, string code, string productId, string activationDate)
        {
            var res = new BtcMTSFERID3BaseResult { Success = true };
            try
            {
                var license = BtcEntityHelperBase.GetEntity("BtcLicenses", new Dictionary<string, object> { { "BtcUcdNumber", code } }, UserConnection);
                if (license == null)
                {
                    return new BtcMTSFERID3BaseResult { Success = false, Error = "УКД з даним кодом не знайдено" };
                }
                var contact = BtcEntityHelperBase.GetEntity("Contact", new Dictionary<string, object> { { "BtcBitrixId", userId } }, UserConnection);
                if (contact == null)
                {
                    return new BtcMTSFERID3BaseResult { Success = false, Error = "Користувача не знайдено" };
                }

				var contactCommunicationEntity = BtcEntityHelperBase.GetEntity("ContactCommunication",
            	new Dictionary<string, object>
            	{
            	    { "CommunicationType", new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd") },//Email основний
            	    { "Contact", contact.PrimaryColumnValue }
            	}, UserConnection);

                var emailActive = contactCommunicationEntity != null ?
                    contactCommunicationEntity.PrimaryDisplayColumnValue :
                    contact.GetTypedColumnValue<string>("Email");
				license.SetColumnValue("BtcEmailActive", emailActive);
				license.SetColumnValue("BtcPINactive", contact.GetTypedColumnValue<string>("BtcPINCode"));
                license.SetColumnValue("BtcBitrixIDActive", userId);
                license.SetColumnValue("BtcUcdProductCode", productId);
                license.SetColumnValue("BtcLookup1Id", contact.PrimaryColumnValue);
                license.SetColumnValue("BtcDatetime1", DateTime.Parse(activationDate, null, DateTimeStyles.RoundtripKind));
				license.SetColumnValue("BtcUKDStageId", new Guid("42297a46-4e71-465f-8124-804f1a8d583d"));//Активний
                license.Save(false);
                return res;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error($"Error__BtcMTSFERID3Helper_ActivateLicense, User ID: {userId}, UcdNumber: {code}, Product code: {productId}, " +
                    $"Activation Date: {activationDate}", ex);
                res = new BtcMTSFERID3BaseResult { Success = false, Error = ex.Message };
            }
            return res;
        }

        public BtcMTSFERID3BaseResult SendLicense(Guid licenseId)//API4 add_ukd
        {
			var res = new BtcMTSFERID3BaseResult { Success = true };
            try
            {
                var authorizationResponse = GetToken();
				if(authorizationResponse == null)
				{
					throw new Exception("SendLicense_AuthorizationException");
				}
                if (authorizationResponse.Status == 1)
                {
                    throw new Exception(authorizationResponse.Error_messages);
                }

                var license = BtcEntityHelperBase.GetEntity("BtcLicenses", licenseId, new List<string> { "BtcUcdContact.BtcBitrixId", "BtcUcdProduct.Code" }, UserConnection);
                if (license == null)
                {
                    res.Success = false;
                    res.Error = "УКД не знайдено";
                    return res;
                }
                var licenseNumber = license.GetTypedColumnValue<string>("BtcUcdNumber");
                var typeCodeID = license.GetTypedColumnValue<Guid>("BtcUcdTypeId").ToString();
                var productID = license.GetTypedColumnValue<string>("BtcUcdProduct_Code");
                var userID = license.GetTypedColumnValue<string>("BtcUcdContact_BtcBitrixId");
                var dateStart = license.GetTypedColumnValue<DateTime>("BtcUcdStartDate").ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
                var dateEnd = license.GetTypedColumnValue<DateTime>("BtcFinshDate").ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
                var createDate = license.GetTypedColumnValue<DateTime>("CreatedOn").ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
				if (string.IsNullOrWhiteSpace(userID))
				{
					userID = "0";
				}

                object objectBody = new
                {
                    code = licenseNumber,
                    type_code = typeCodeID,
                    productID = productID,
                    userID = userID,
                    dateStart = dateStart,
                    dateEnd = dateEnd,
                    createDate = createDate
                };
                var body = JsonConvert.SerializeObject(objectBody);

                var url = SysSettings.GetValue(UserConnection, "Id3ApiUrl", string.Empty);
                var uri = new Uri(url + "/api/add_ukd");
                var request = HttpWebRequest.Create(uri) as HttpWebRequest;
                request.Method = "POST";
                request.Headers.Add("x-dodtk-tka", authorizationResponse.Token);
                request.ContentType = "application/json";

                using (var requestStream = request.GetRequestStream())
                {
                    using (var writer = new StreamWriter(requestStream))
                    {
                        writer.Write(body);
                    }
                }

                using (var GetResponse = (HttpWebResponse)request.GetResponse())
                {
                    using (var reader = new StreamReader(GetResponse.GetResponseStream()))
                    {
                        var response = reader.ReadToEnd();
                        JsonConvert.DeserializeObject<SendLicenseResponse>(response);

                        license.SetColumnValue("BtcSendedInID3", true);
                        license.Save(false);
                    }
                }
            }
            catch (WebException ex)
            {
                res.Success = false;
                using (var GetResponse = ex.Response)
                {
                    using (var reader = new StreamReader(GetResponse.GetResponseStream()))
                    {
                        var exResponse = reader.ReadToEnd();
                        var exResponseObject = JsonConvert.DeserializeObject<SendLicenseResponse>(exResponse);
                        if (exResponseObject.Status == 1)
                        {
                            res.Error = exResponseObject.Error_messages;
                            LogManager.GetLogger("Id3").Error("Error__BtcMTSFERID3Helper_SendLicense: " + exResponseObject.Error_messages);
                        }
                    }
                }
            }
            return res;
        }

        private AuthorizationResponse GetToken()
        {
            var email = (string)SysSettings.GetValue(UserConnection, "BtcAuthorizationID3Email");
            var password = (string)SysSettings.GetValue(UserConnection, "BtcAuthorizationID3Password");
            var url = SysSettings.GetValue(UserConnection, "Id3ApiUrl", string.Empty);
            var uri = new Uri(url + "/api/login");
            var request = HttpWebRequest.Create(uri) as HttpWebRequest;
            var body = JsonConvert.SerializeObject(new
            {
                email,
                password
            });
            request.Method = "POST";
            request.ContentType = "application/json";
            using (var requestStream = request.GetRequestStream())
            {
                using (var writer = new StreamWriter(requestStream))
                {
                    writer.Write(body);
                }
            }

            using (var webResponse = (HttpWebResponse)request.GetResponse())
            {
                using (var reader = new StreamReader(webResponse.GetResponseStream()))
                {
                    var response = reader.ReadToEnd();
                    var authorizationResponse = JsonConvert.DeserializeObject<AuthorizationResponse>(response);
                    return authorizationResponse;
                }
            }
        }

        private (bool notOverLimit, Entity License, string BtcUcdTypeName) MakeLicense(Entity user, string productId, string ukdType)
        {
            var logger = LogManager.GetLogger("MakeLicense");
            logger.Info($"Make License started for UserId: {user.PrimaryColumnValue}, ProductId: {productId}, UkdType: {ukdType}");

            var typeId = new Guid(ukdType);
            var type = BtcEntityHelperBase.GetEntity("BtcUcdType", typeId, UserConnection);
            var typeName = type.GetTypedColumnValue<string>("Name");

            var product = BtcEntityHelperBase.GetEntity("Product", new Dictionary<string, object> { { "Code", productId } }, UserConnection);
            var periodDD = product.GetTypedColumnValue<int>("BtcPeriodClientDD");
            var period = product.GetTypedColumnValue<int>("BtcPeriodClientUcd");
            var verificationPeriod = DateTime.Now.AddDays(-period);
            var filter =
                new Dictionary<string, object>
                {
                    {"BtcUcdContact", user.PrimaryColumnValue},
                    {"BtcUcdType", typeId},
                    {"BtcUcdProduct", product.PrimaryColumnValue}
                };
            var licenses = BtcEntityHelperBase.GetEntities("BtcLicenses", filter, new List<string>(), UserConnection)
                .Where(x => x.GetTypedColumnValue<DateTime>("CreatedOn") >= verificationPeriod);
            var limit = product.GetTypedColumnValue<int>("BtcLimitClientUcd");

            logger.Info($"Existing licenses: {licenses.Count()} compare with limit: {limit} for UserId: {user.PrimaryColumnValue}, ProductId: {productId}, UkdType: {ukdType}");

            if (licenses.Count() >= limit)
            {
                logger.Warn($"UserId: {user.PrimaryColumnValue} has reached the license limit for ProductId: {productId}");
                return (false, null, typeName);
            }

            logger.Info($"Creating new license for UserId: {user.PrimaryColumnValue}, ProductId: {productId}");

            var newLicense = BtcEntityHelperBase.CreateEntity("BtcLicenses", UserConnection);
            newLicense.SetColumnValue("BtcUcdContactId", user.PrimaryColumnValue);
            newLicense.SetColumnValue("BtcUcdTypeId", typeId);
            newLicense.SetColumnValue("BtcUcdProductId", product.PrimaryColumnValue);
            newLicense.SetColumnValue("BtcUKDStageId", new Guid("948cd0e1-c5c9-443e-8fa5-b76fddef61ab"));//Створений
            newLicense.SetColumnValue("BtcUcdStartDate", DateTime.Now.Date.AddMinutes(1));
            newLicense.SetColumnValue("BtcFinshDate", DateTime.Now.Date.AddMinutes(1).AddDays(periodDD));
            newLicense.Save(false);

            logger.Info($"New license created for UserId: {user.PrimaryColumnValue}");

            return (true, newLicense, typeName);
        }
    }

    [DataContract]
    public class BtcMTSFERID3BaseResult
    {
        [DataMember]
        public bool Success { get; set; }
        [DataMember]
        public string Error { get; set; }
    }

    [DataContract]
    public class BtcMTSFERID3GetOrCreateUserResult : BtcMTSFERID3BaseResult
    {
        [DataMember(Name = "userID")]
        public string UserID { get; set; }
        [DataMember(Name = "updateDate")]
        public string UpdateDate { get; set; }
        [DataMember(Name = "email")]
        public string Email { get; set; }
        [DataMember(Name = "lname")]
        public string LastName { get; set; }
        [DataMember(Name = "fname")]
        public string FirstName { get; set; }
        [DataMember(Name = "isnew")]
        public int IsNew { get; set; }
        [DataMember(Name = "contactId")]
        public string ContactId { get; set; }
    }

    [DataContract]
    public class AuthorizationResponse
    {
        [DataMember(Name = "status")]
        public int Status { get; set; }
        [DataMember(Name = "token")]
        public string Token { get; set; }
        [DataMember(Name = "error_messages")]
        public string Error_messages { get; set; }
    }

    [DataContract]
    public class SendLicenseResponse
    {
        [DataMember(Name = "status")]
        public int Status { get; set; }
        [DataMember(Name = "error_messages")]
        public string Error_messages { get; set; }
    }

    [DataContract]
    public class BtcMTSFERID3GetLicenseResult : BtcMTSFERID3BaseResult
    {
        [DataMember]
        public string UserID { get; set; }
        [DataMember]
        public string ProductID { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string DateStart { get; set; }
        [DataMember]
        public string DateEnd { get; set; }
        [DataMember]
        public string CreateDate { get; set; }
        [DataMember]
        public string BtcUcdType { get; set; }
    }
}
