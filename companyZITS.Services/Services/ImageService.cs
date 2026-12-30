using companyZITS.Services.IServices;
using System.Net.Http;
using static System.Net.Mime.MediaTypeNames;
using ZXing;

namespace companyZITS.Services.Services
{
    public class ImageService : IImageService
    {
        private const string FileUploadPath = "wwwroot\\UploadedFiles";
        private const string DefaultImagesPath = "DefaultImages";


        public bool CheckSize(string base64String)
        {
            var stringLength = base64String.Length - "data:image/png;base64,".Length;
            var sizeInBytes = 4 * Math.Ceiling(Convert.ToDouble((stringLength / 3))) * 0.5624896334383812;
            var sizeInKb = sizeInBytes / 1000;
            if (sizeInKb > 5120)
                return true;
            return false;
        }
        public bool IsBase64(string? base64String)
        {
            try
            {
                if (string.IsNullOrEmpty(base64String) || base64String.Length < 50)
                    return false;

                if (base64String.Contains(";base64,")) return true;

                Convert.FromBase64String(base64String);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public string Upload(string imgName, string? base64String, string imagesPath)
        {
            try
            {
                string fileDirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), FileUploadPath, imagesPath);
                if (!Directory.Exists(fileDirectoryPath))
                {
                    Directory.CreateDirectory(fileDirectoryPath);
                }

                if (!string.IsNullOrWhiteSpace(base64String))
                {
                    string fileContent = base64String;
                    string fileType = ".png"; // الأنسب للـ Base64 ده، أو ".jpg" حسب الافتراضي عندك

                    if (base64String.Contains(";base64,"))
                    {
                        string[] base64Parts = base64String.Split(new[] { ";base64," }, StringSplitOptions.None);
                        string metadata = base64Parts[0];
                        fileContent = base64Parts[1];

                        fileType = ".jpg";
                        if (metadata.Contains("data:application/pdf"))
                            fileType = ".pdf";
                        else if (metadata.Contains("data:image/png"))
                            fileType = ".png";
                        else if (metadata.Contains("data:image/jpeg"))
                            fileType = ".jpg";
                    }
                    else
                    {
                        // لو Base64 خام، نقدر نعرف نوعه من أول حرفين (iVBOR = PNG، /9j/ = JPEG)
                        if (fileContent.StartsWith("/9j/"))
                            fileType = ".jpg";
                        else if (fileContent.StartsWith("iVBOR"))
                            fileType = ".png";
                    }

                    string fileName = imgName + fileType;
                    string filePath = Path.Combine(fileDirectoryPath, fileName);

                    var bytes = Convert.FromBase64String(fileContent);
                    using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                    }

                    return $"/{imagesPath}/{fileName}";
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading file: {ex.Message}");
                return string.Empty;
            }
        }
        public bool DeleteFile(string imageNameWithPath)
        {
            try
            {
                string fileDirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), FileUploadPath);
                string filePath = fileDirectoryPath + $"/{imageNameWithPath}";

                // تأكد أن الصورة ليست داخل فولدر DefaultImages
                if (filePath.Contains(DefaultImagesPath, StringComparison.OrdinalIgnoreCase))
                {
                    // الصورة افتراضية → لا نحذفها
                    return false;
                }

                System.IO.File.Delete(filePath);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
