using companyZITS.Core.Results;


namespace companyZITS.Core.Errors.General
{
    public class GeneralErrors
    {
        public static Error ImageNotFound => Error.NotFound("imageNotFound", "Image not found.");
        public static Error MenuNotFound => Error.NotFound("menuNotFound", "Menu not found.");
        public static Error NotFoundRow => Error.Validation("notFoundRow", "Row Not Found.");
        public static Error InvalidImage => Error.Validation("invalidImage", "Invalid image.");
        public static Error NameRequired => Error.Validation("nameRequired", "Invalid image.");
        public static Error UserNotFound => Error.NotFound("userNotFound", "User does not exist.");
        public static Error CheckRole => Error.NotFound("checkRole", "User not found or invalid role.");
        public static Error OperationNotAllowed => Error.Forbidden("operationNotAllowed", "Operation not allowed.");
        public static Error InvalidData => Error.Validation("invalidData", "Invalid cart data.");
    }
}
