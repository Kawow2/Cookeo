using Domain.Errors;

namespace Application.Result
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public string? ErrorMessage { get; }
        public T? Value { get; }
        public EErrorCodes ErrorCode { get; }

        public Result(bool isSuccess, T value)
        {
            IsSuccess = isSuccess;
            Value = value;
        }

        public Result(bool isSuccess, string errorMessage, EErrorCodes errorCode)
        {
            IsSuccess = isSuccess;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(true, value);
        }

        /// <summary>
        /// Cosntructeur en cas d'erreur
        /// </summary>
        /// <param name="errorMessage">Message d'erreur</param>
        /// <param name="errorCode"></param>
        /// <returns></returns>
        public static Result<T> Failure(string errorMessage, EErrorCodes errorCode)
        {
            return new Result<T>(false, errorMessage, errorCode);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="onSuccess">Method executed if success</param>
        /// <param name="onFailure">method executed if failed</param>
        /// <returns></returns>
        public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<ErrorDetail, TResult> onFailure)
        {
            return IsSuccess
                ? onSuccess(Value)
                : onFailure(new ErrorDetail(ErrorMessage, ErrorCode));
        }
    }

    public record ErrorDetail(string Message, EErrorCodes Code);


}
