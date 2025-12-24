namespace Expertus.Creatio.Data.Exceptions;

public class ApiException : Exception
{
    public int StatusCode { get; set; }
    public object Response { get; set; }

    public ApiException(int statusCode, object response)
    {
        StatusCode = statusCode;
        Response = response;
    }
}
