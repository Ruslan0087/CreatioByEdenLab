 using Btech.Base.Log;
using System;
using System.Globalization;
using System.Linq;
using Terrasoft.Common;
using Terrasoft.Core;

namespace Btech.YouControl
{
    public interface IErrorHandler
    {
        string ProcessError();
    }
    public class ErrorHandler : IErrorHandler
    {
        protected CultureInfo Uk = CultureInfo.CreateSpecificCulture("uk-UA");
        protected CultureInfo En = CultureInfo.CreateSpecificCulture("en-US");
        protected LocalizableString Error = new LocalizableString();

        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "Невідома помилка. Для її вирішення, будь ласка, зверніться до підтримки BeTech за адресою marketplace@btbpm.com");
            Error.SetCultureValue(En, "Unknown error. Please, contact BeTech Support at marketplace@btbpm.com to resolve");

            return Error;
        }
    }
    public class ErrorVATHandler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "Дані про ПДВ не оновлені.");
            Error.SetCultureValue(En, "VAT data is not updated.");
            return Error;
        }
    }
    public class ErrorEmptyEdrpouHandler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "Поле ЄДРПОУ пусте, перевірте чи були збережені дані після редагування.");
            Error.SetCultureValue(En, "The EDRPOU field is empty, check whether the data has been saved before editing.");
            return Error;
        }
    }
    public class ErrorIncorrectEdrpouHandler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "Помилка при отриманні даних! Перевірте правильність ЕДРПОУ, та спробуйте повторити запит через декілька хвилин.");
            Error.SetCultureValue(En, "Error getting data! Please check your EDRPOU and try again in a few minutes.");
            return Error;
        }
    }
    public class Error400Handler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "400: Помилка при отриманні даних. Перевірте правильність коду ЄДРПОУ, та спробуйте повторити запит через декілька хвилин");
            Error.SetCultureValue(En, "400 - Error while receiving data. Check the correctness of the EDRPOU code, and try to repeat the request in a few minutes");

            return Error;
        }
    }
    public class Error401Handler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "401: API ключі відсутні або невірні. Перевірте правильність заповнення API ключів в Системних налаштуваннях, або уточніть актуальність API ключів в техпідтримці YouControl. support@youcontrol.atlassian.net");
            Error.SetCultureValue(En, "401: API keys missing or invalid. Check the correct filling of the API keys in the System settings, or check the relevance of the API keys in YouControl technical support. support@youcontrol.atlassian.net");


            return Error;
        }
    }
    public class Error403Handler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "403: Помилка при отриманні даних. Звернуться до менеджера YouControl та уточність актуальність договору. Можливо завершився темрін придатності договору або використано всі доступні запити");
            Error.SetCultureValue(En, "403: Error while receiving data. Contact the manager of YouControl and clarify the relevance of the contract. The contract may have expired or all available requests have been used");

            return Error;
        }
    }
    public class Error404Handler : ErrorHandler, IErrorHandler
    {
        string IErrorHandler.ProcessError()
        {
            Error.SetCultureValue(Uk, "404: Контрагента з таким кодом ЄДРПОУ не існує або інформація відсутня");
            Error.SetCultureValue(En, "404: Account with this EDRPOU code does not exist or the information is missing");

            return Error;
        }
    }
    public class Result
    {
        private readonly Exception _exception;
        private readonly string _className;
        private readonly string _methodName;
        private readonly UserConnection _UserConnection;
        private IErrorHandler _errorHandler;
        public Result(Exception exception, UserConnection UserConnection, string className, string methodName)
        {
            _exception = exception;
            _UserConnection = UserConnection;
            _className = className;
            _methodName = methodName;
        }
        public void SetErrorHandler(IErrorHandler handler)
        {
            _errorHandler = handler;
        }
        public string ProcessResult()
        {
            BtcLogHelperBase.AddRecordLogEx($"Error__{_className}_{_methodName}", _exception, _UserConnection);
            return _errorHandler.ProcessError();
        }
    }
    public static class BtcYouScoreErrorHelper
    {
        public static string ProcessError(Exception exception, UserConnection UserConnection, string className, string methodName)
        {
            Result res = new Result(exception, UserConnection, className, methodName);
            string[] keys = new string[] { "(404)", "(403)", "(401)", "(400)", "No system setting value exists", 
                "Empty EDRPOU", "VAT Error", "Incorrect EDRPOU" };

            string sKeyResult = keys.FirstOrDefault(s => exception.Message.Contains(s));
            
            switch (sKeyResult)
            {
                case "(404)":
                    res.SetErrorHandler(new Error404Handler());
                    break;
                case "(403)":
                    res.SetErrorHandler(new Error403Handler());
                    break;
                case "(401)":
                    res.SetErrorHandler(new Error401Handler());
                    break;
                case "VAT Error":
                    res.SetErrorHandler(new ErrorVATHandler());
                    break;
                case "No system setting value exists":
                    res.SetErrorHandler(new Error401Handler());
                    break;
                case "Empty EDRPOU":
                    res.SetErrorHandler(new ErrorEmptyEdrpouHandler());
                    break;
                case "Incorrect EDRPOU":
                    res.SetErrorHandler(new ErrorIncorrectEdrpouHandler());
                    break;
                case "(400)":
                    res.SetErrorHandler(new Error400Handler());
                    break;
                default:
                    res.SetErrorHandler(new ErrorHandler());
                    break;
            }
            return res.ProcessResult();
        }
    }
}
