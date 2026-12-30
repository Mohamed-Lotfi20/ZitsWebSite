using companyZITS.Core.Results;

namespace companyZITS.Core.Errors.Albums;

public static class AlbumErrors
{
    public static Error AlbumNotFound => Error.NotFound("albumNotFound", "Album does not exist.");
    public static Error CannotDeleteThisAlbum => Error.Conflict("cannotDeleteThisAlbum", "This album cannot be deleted.");
    public static Error MaximumImagesExceeded => Error.Validation("maximumImagesExceeded", "Maximum number of images exceeded.");
    public static Error CannotEditThisAlbumName => Error.Conflict("cannotEditThisAlbumName",   "Cannot edit this album name.");
}
