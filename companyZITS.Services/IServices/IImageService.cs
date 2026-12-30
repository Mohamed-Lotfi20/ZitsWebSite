namespace companyZITS.Services.IServices
{
    public interface IImageService
    {
        bool IsBase64(string? base64String);
        bool CheckSize(string base64String);
        string Upload(string imgName, string? base64String, string imagesPath);
        bool DeleteFile( string imageNameWithPath);
    }
}
