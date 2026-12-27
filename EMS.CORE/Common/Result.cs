namespace EMS.CORE.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string Error { get; }
        public T Value { get; }
        public ErrorType ErrorType { get; }

        private Result(bool isSuccess, T value, string error, ErrorType errorType)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
            ErrorType = errorType;
        }

        public static Result<T> Success(T value) => new(true, value, null, ErrorType.None);

        public static Result<T> Failure(string error, ErrorType errorType) => new(false, default, error, errorType);
    }
}