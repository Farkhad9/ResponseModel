namespace responsemodel.Dtos.Response
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        // Успешный ответ
        public static ApiResponse<T> Ok(T data, string message = "Success") =>
            new()
            {
                Success = true,
                Message = message,
                Data = data,
                Errors = null
            };

        // Ответ с ошибкой
        public static ApiResponse<T> Fail(string error, string message = "Error") =>
            new()
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = new List<string> { error }
            };

        // Ответ с несколькими ошибками
        public static ApiResponse<T> Fail(List<string> errors, string message = "Validation Error") =>
            new()
            {
                Success = false,
                Message = message,
                Data = default,
                Errors = errors
            };
    }
}
