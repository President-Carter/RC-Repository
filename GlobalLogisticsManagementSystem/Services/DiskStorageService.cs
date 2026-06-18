namespace GlobalLogisticsManagementSystem.Services
{
    public class DiskStorageService : IFileStorageService
    {
        private readonly string _storageRootDirectory;
        private static readonly string AllowedExtension = ".pdf";

        public DiskStorageService(IWebHostEnvironment webHostEnvironment)
        {
            // Sets storage path within a secure folder on the server
            _storageRootDirectory = Path.Combine(webHostEnvironment.ContentRootPath, "App_Data", "SecureAgreements");

            if (!Directory.Exists(_storageRootDirectory))
            {
                Directory.CreateDirectory(_storageRootDirectory);
            }
        }

        public async Task<(string UniqueFileName, string UploadedFullPath)> StoreContractPdfAsync(IFormFile uploadedFile)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
            {
                throw new ArgumentException("The uploaded file payload is empty or invalid.");
            }

            // Strict File Type Validation (Extension checking)
            var fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
            if (fileExtension != AllowedExtension)
            {
                throw new InvalidOperationException("Security Violation: Only valid document types (.pdf) are permitted.");
            }

            // Multi-Layer Content Verification (Magic Number validation for PDF format: %PDF-)
            using (var streamReader = new BinaryReader(uploadedFile.OpenReadStream()))
            {
                if (uploadedFile.Length > 4)
                {
                    byte[] fileHeader = streamReader.ReadBytes(4);
                    // Match hex bytes for "%PDF"
                    if (fileHeader[0] != 0x25 || fileHeader[1] != 0x50 || fileHeader[2] != 0x44 || fileHeader[3] != 0x46)
                    {
                        throw new InvalidOperationException("Security Violation: File contains a false extension; data is not a real PDF.");
                    }
                }
            }

            // Robust Handling: Prevent file collisions using a randomized UUID/GUID pattern
            string safeUuidName = $"{Guid.NewGuid()}{AllowedExtension}";
            string calculatedDestinationPath = Path.Combine(_storageRootDirectory, safeUuidName);

            // Save stream to physical file directory storage safely
            using (var destinationStream = new FileStream(calculatedDestinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                await uploadedFile.CopyToAsync(destinationStream);
            }

            return (safeUuidName, calculatedDestinationPath);
        }

        public async Task<byte[]> GetContractPdfBytesAsync(string pathOnDisk)
        {
            if (!File.Exists(pathOnDisk))
            {
                throw new FileNotFoundException("The specified tracking document could not be located on the server filesystem.");
            }

            return await File.ReadAllBytesAsync(pathOnDisk);
        }
    }
}
