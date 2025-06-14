namespace Shared.SeedWork
{
    public class ApiResult
    {
        public ApiResult()
        { }

        public ApiResult(bool isSucceeded, int statusCode = 200, string? message = null)
        {
            Message = message;
            IsSucceeded = isSucceeded;
            StatusCode = statusCode;
        }

        public bool IsSucceeded { get; set; }
        public string? Message { get; set; }
        public int StatusCode { get; set; }
    }
}
