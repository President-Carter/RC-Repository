namespace GlobalLogisticsManagementSystem.Services
{
    public interface IFileStorageService
    {
        /// Validates and saves a contract PDF file securely using a unique UUID/GUID naming scheme.
        Task<(string UniqueFileName, string UploadedFullPath)> StoreContractPdfAsync(IFormFile uploadedFile);

        /// Retrieves the byte stream of a contract PDF for secure client download.
        Task<byte[]> GetContractPdfBytesAsync(string pathOnDisk);
    }
}
