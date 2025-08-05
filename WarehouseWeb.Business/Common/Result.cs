namespace WarehouseWeb.Business.Common;

public class Result<T> : Result
{
    public T? Value { get; }
    
    private Result(T value) : base(true, null!)
    {
        Value = value;
    }

    private Result(Error error) : base(false, error)
    {
        Value = default!;
    }
        
    public static Result<T> Success(T value) 
        => new (value);

    public static Result<T> Failure(Error error)
        => new (error);
}


public class Result
{
    public bool IsSuccess { get; }
    public Error? Error { get; }
    
    protected Result(bool isSuccess, Error error)
    {
        if(error is null && isSuccess is false)
            throw new ArgumentNullException("Invalid error", nameof(error));
        
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new (true, null!);
    public static Result Failure(Error error) => new (false, error);
}
