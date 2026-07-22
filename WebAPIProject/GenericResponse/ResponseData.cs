namespace WebAPIProject.GenericResponse
{
    public class ResponseData<T>
    {
        public T? Data { get; set; }

        public string? Message { get; set; }

        public bool Status { get; set; } = false;

        public static ResponseData<T> Success(T data, string message)
        {
            return new ResponseData<T>
            {
                Data = data,
                Message = message,
                Status= true
            };
        }

        public static ResponseData<T> Failure(T data, string message)
        {
            return new ResponseData<T>
            {
                Data = data,
                Message = message,
                Status = false
            };
        }
    }
}
