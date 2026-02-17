namespace InfluencerAdvertiserPlatform.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int StatusCode { get; set; }

    public ApiResponse(bool success, string message, T? data, int statusCode = 200)
    {
        Success = success;
        Message = message;
        Data = data;
        StatusCode = statusCode;
    }

    public static ApiResponse<T> SuccessResponse(T? data, string message = "Success")
    {
        return new ApiResponse<T>(true, message, data, 200);
    }

    public static ApiResponse<T> ErrorResponse(string message, int statusCode = 400)
    {
        return new ApiResponse<T>(false, message, default, statusCode);
    }
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }

    public ApiResponse(bool success, string message, int statusCode = 200)
    {
        Success = success;
        Message = message;
        StatusCode = statusCode;
    }

    public static ApiResponse SuccessResponse(string message = "Success")
    {
        return new ApiResponse(true, message, 200);
    }

    public static ApiResponse ErrorResponse(string message, int statusCode = 400)
    {
        return new ApiResponse(false, message, statusCode);
    }
}
