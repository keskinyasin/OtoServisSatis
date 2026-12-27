namespace OtoServisSatis.WebUI.Utils
{
    public class FileHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

        public static async Task<string> FileLoaderAsync(IFormFile? formFile, string filePath = "/Img/")
        {
            if (formFile is null || formFile.Length == 0)
            {
                return "";
            }

            var extension = Path.GetExtension(formFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Yalnızca resim dosyası yüklenebilir.");
            }

            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.Trim('/'));
            Directory.CreateDirectory(folder);

            // Aynı adlı iki resim birbirinin üzerine yazılmasın diye benzersiz ad verilir.
            var fileName = $"{Guid.NewGuid():N}{extension}";
            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await formFile.CopyToAsync(stream);
            return fileName;
        }
    }
}
