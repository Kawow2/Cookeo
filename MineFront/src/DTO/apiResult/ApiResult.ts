export class ApiResult<T> {
  public readonly isSuccess: boolean;
  public readonly errorMessage: string | null;
  public readonly value: T | null;

  private constructor(
    isSuccess: boolean,
    value: T | null,
    errorMessage: string | null
  ) {
    this.isSuccess = isSuccess;
    this.value = value;
    this.errorMessage = errorMessage;
  }

  public static success<T>(value: T): ApiResult<T> {
    return new ApiResult<T>(true, value, null);
  }

  public static failure<T>(errorMessage: string): ApiResult<T> {
    return new ApiResult<T>(false, null, errorMessage);
  }
}
