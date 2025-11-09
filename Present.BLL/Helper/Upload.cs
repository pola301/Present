using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace Present.BLL.Helper
{
    public static class Upload
    {
        public static string UploadFile(string folderName, IFormFile file)
        {
            // ✅ Prevent null or empty uploads
            if (file == null || file.Length == 0)
                return null;

            try
            {
                // ✅ Build full folder path under wwwroot
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);

                // ✅ Create folder if it doesn't exist
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // ✅ Generate a unique file name to avoid duplicates
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                // ✅ Combine folder and file name
                string finalPath = Path.Combine(folderPath, fileName);

                // ✅ Save the file to disk
                using (var stream = new FileStream(finalPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // ✅ Return the relative path (so <img src> works)
                return "/" + folderName + "/" + fileName;
            }
            catch (Exception ex)
            {
                // Log the actual error for debugging
                Console.WriteLine($"[UploadFile ERROR] {ex.Message}");
                return null; // don't crash app
            }
        }

        public static string RemoveFile(string folderName, string fileName)
        {
            try
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return "File Deleted";
                }

                return "File Not Found";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RemoveFile ERROR] {ex.Message}");
                return "Error deleting file";
            }
        }
    }
}
