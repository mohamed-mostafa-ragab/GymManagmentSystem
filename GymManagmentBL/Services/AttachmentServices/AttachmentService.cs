using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;


namespace GymManagmentBLL.Services.AttachmentServices
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment _env;

        public AttachmentService(IWebHostEnvironment env)
        {
            _env = env;
        }

        private readonly string[] AllowedEx = { ".jpg", ".jpeg", ".png" };
        private readonly long MaxFileSize = 5 * 1024 * 1024;

        public string? Upload(string folderName, IFormFile file)
        {
            try
            {

                if (file is null || folderName is null || file.Length == 0) return null;
                if (file.Length > MaxFileSize) return null;
                var Extenion = Path.GetExtension(file.FileName).ToLower();
                if (!AllowedEx.Contains(Extenion)) return null;

                var folderpath = Path.Combine(_env.WebRootPath, "images", folderName);
                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }

                var fileName = Guid.NewGuid().ToString() + Extenion;

                var filePath = Path.Combine(folderpath, fileName);

                using var fileStream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(fileStream);

                return fileName;
            }
            catch (Exception ex){
                Console.WriteLine(ex);
                return null;
            }

        }
        public bool Delete(string folderName, string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(fileName)) return false;
                var fullpath= Path.Combine(_env.WebRootPath,"images",folderName, fileName);
                if (File.Exists(fullpath)){
                    File.Delete(fullpath);
                    return true;
                }
                return false;


            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

    }
}
