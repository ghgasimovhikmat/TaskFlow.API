namespace TaskFlow.Api.DTOs
{
    public class ApiResponse<TData>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public TData? Data { get; set; }
        public object? Errors { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;


        public static ApiResponse<TData> Create(bool success, int statusCode, string message, TData? data = default, object? errors = null) =>
            new()
            {
                Success = success,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = errors
            };

        public static ApiResponse<TData> Ok(TData data, string message = "Request successful") =>
            Create(true, 200, message, data);

        public static ApiResponse<TData> Created(TData data, string message = "Resource created successfully") =>
            Create(true, 201, message, data);

        public static ApiResponse<TData> NoContent(string message = "Operation completed successfully") =>
            Create(true, 200, message);

        public static ApiResponse<TData> NotFound(string message = "Resource not found") =>
            Create(false, 404, message);

        public static ApiResponse<TData> BadRequest(string message, object? errors = null) =>
            Create(false, 400, message, errors: errors);

        public static ApiResponse<TData> Unauthorized(string message = "Unauthorized") =>
            Create(false, 401, message);

        public static ApiResponse<TData> Conflict(string message) =>
            Create(false, 409, message);

        public static ApiResponse<TData> Error(int statusCode, string message, object? errors = null) =>
            Create(false, statusCode, message, errors: errors);
    }

}
