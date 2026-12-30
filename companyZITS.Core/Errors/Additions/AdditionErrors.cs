using companyZITS.Core.Results;


namespace companyZITS.Core.Errors.Additions;

public static class ProductAdditionErrors
{
    public static Error ProductNotFound =>
        Error.NotFound("productNotFound", "Product does not exist.");

    public static Error AdditionNotFound =>
        Error.NotFound("additionNotFound", "Addition does not exist.");

    public static Error InvalidParentProduct =>
        Error.Validation("invalidParentProduct", "Invalid parent product.");

    public static Error CannotConvertProductToAddition =>
        Error.Conflict("cannotConvertProductToAddition", "This product is not an addition.");

    public static Error CannotAddAdditionToAddition =>
        Error.Conflict("cannotAddAdditionToAddition", "Cannot add an addition to another addition.");
}
