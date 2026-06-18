using GlobalLogisticsManagementSystem.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Moq;
using System.Threading.Tasks;

namespace GlobalLogisticsManagementSystem.QC
{
    public class FileValidationSecurityTests
    {
        private readonly Mock<IWebHostEnvironment> _mockEnvironment;

        public FileValidationSecurityTests()
        {
            _mockEnvironment = new Mock<IWebHostEnvironment>();
            // Configures the mock environment to use the current test environment running folder
            _mockEnvironment.Setup(m => m.ContentRootPath).Returns(Directory.GetCurrentDirectory());
        }

        [Fact]
        public async Task StoreContractPdf_MaliciousExecutableExtension_ThrowsInvalidOperationException()
        {
            // Arrange
            var serviceInstance = new DiskStorageService(_mockEnvironment.Object);
            var mockMaliciousFile = new Mock<IFormFile>();

            // Setup properties to simulate an attack vector file (.exe disguised as data)
            mockMaliciousFile.Setup(f => f.FileName).Returns("invoice_virus_payload.exe");
            mockMaliciousFile.Setup(f => f.Length).Returns(1024);

            // Act & Assert: Verify that uploading a restricted file type (.exe) throws an exception
            var exceptionResult = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await serviceInstance.StoreContractPdfAsync(mockMaliciousFile.Object);
            });

            Assert.Contains("Only valid document types (.pdf) are permitted", exceptionResult.Message);
        }

        [Fact]
        public async Task StoreContractPdf_SpoofedExtensionFakeHeader_ThrowsException()
        {
            // Arrange
            var serviceInstance = new DiskStorageService(_mockEnvironment.Object);
            var mockSpoofedFile = new Mock<IFormFile>();

            // The filename looks correct, but the internal content is raw text instead of actual PDF bytes
            var fakeContentBytes = Encoding.UTF8.GetBytes("Plain text content matching nothing safe.");
            var multiStream = new MemoryStream(fakeContentBytes);

            mockSpoofedFile.Setup(f => f.FileName).Returns("spoofed_document.pdf");
            mockSpoofedFile.Setup(f => f.Length).Returns(multiStream.Length);
            mockSpoofedFile.Setup(f => f.OpenReadStream()).Returns(multiStream);

            // Act & Assert: Verify our system detects fake extensions through file-signature validation
            var failureResult = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await serviceInstance.StoreContractPdfAsync(mockSpoofedFile.Object);
            });

            Assert.Contains("File contains a false extension", failureResult.Message);
        }

        [Fact]
        public async Task StoreContractPdf_ValidPdfSignature_SavesSuccessfullyAndReturnsPath()
        {
            // Arrange
            var serviceInstance = new DiskStorageService(_mockEnvironment.Object);
            var mockValidFile = new Mock<IFormFile>();

            // Mock an actual valid PDF signature content header (%PDF-1.4)
            var validPdfBytes = Encoding.UTF8.GetBytes("%PDF-1.4 standard content container text format");
            var validStream = new MemoryStream(validPdfBytes);

            mockValidFile.Setup(f => f.FileName).Returns("signed_legal_agreement.pdf");
            mockValidFile.Setup(f => f.Length).Returns(validStream.Length);
            mockValidFile.Setup(f => f.OpenReadStream()).Returns(validStream);

            // Setting up copy stream tracking to verify execution flow
            mockValidFile.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                         .Returns(Task.CompletedTask);

            // Act
            var (uniqueFileName, uploadedFullPath) = await serviceInstance.StoreContractPdfAsync(mockValidFile.Object);

            // Assert
            Assert.NotEmpty(uniqueFileName);
            Assert.NotEmpty(uploadedFullPath);
            Assert.EndsWith(".pdf", uniqueFileName);

            // Clean up the generated physical file tracking token created during the test run
            if (File.Exists(uploadedFullPath))
            {
                File.Delete(uploadedFullPath);
            }
        }
    }
}
