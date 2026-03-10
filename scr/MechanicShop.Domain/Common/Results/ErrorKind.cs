namespace MechanicShop.Domain.Common.Results;

public enum ErrorKind
{
    Failure,
    Unexpected,

    NotFound,
    Validation,
    Unauthorized,
    Forbidden,
    Conflict,

}
