using Microsoft.Identity.Client;

namespace ServiceManagementAPI.Helpers
{
    public class WorkNoteFileHelper
    {
        public const long MaxFileSize = 5 * 1024 * 1024;

        public static readonly string[] AllowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".pdf",
            ".doc",
            ".docx"
        };

        public static void ValidateFile(IFormFile file)
        {
            if (file.Length == 0)
            {
                throw new Exception("File cannot be empty");
            }

            if (file.Length > MaxFileSize)
            {
                throw new Exception("File size cannot exceed 5 MB.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                throw new Exception("Invalid file type. Allowed types: JPG, JPEG, PNG, PDF, DOC, DOCX.");
            }
        }

        public static string GenerateFileName(string originalFileName)
        {
            var extension= Path.GetExtension(originalFileName);

            var uniqueName = Guid.NewGuid().ToString();
            return $"{uniqueName}{extension}";
        }

        public static async Task<string> SaveFileAsync(IFormFile file, string webRootPath)
        {
            var uploadFolder = Path.Combine(webRootPath, "uploads", "worknotes");

            Directory.CreateDirectory(uploadFolder);
            var fileName = GenerateFileName(file.FileName);

            var fielPath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(fielPath, FileMode.Create);

            await file.CopyToAsync(stream);
            var relativFilePath = Path.Combine("uploads", "worknotes", fileName);

            return relativFilePath;
        }

        public static void DeleteFile(string filePath,string webRootPath)
        {
            var PhysicalFilePath = Path.Combine(webRootPath, filePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (File.Exists(PhysicalFilePath))
            {
                File.Delete(PhysicalFilePath);
            }
        }
    }
}
