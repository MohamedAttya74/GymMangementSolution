using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Attachment
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly string[] _allawedExtensions = { ".png" , ".jpg" , ".jpeg" }; 
        public AttachmentService(ILogger<AttachmentService> logger , IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }
        public async Task<string?> UploadAsync(Stream fileStream, string FileName, string FolderName, CancellationToken ct = default)
        {
            // Check If FileStream Is Exist And Can Be Read And have Length
            if (fileStream == null || !fileStream.CanRead || fileStream.Length == 0) return null;
            // Check the size — reject anything over 5 MB.  
            if (fileStream.Length > _maxFileSize)
            {
                _logger.LogError($" File Rejected : File Too Large {fileStream.Length} Bytes ");
                return null;
            }

            // Check the extension — only.jpg.jpeg.png allowed.

            var extension = Path.GetExtension(FileName); 
            if(string.IsNullOrWhiteSpace(extension) || !_allawedExtensions.Contains(extension))
            {
                _logger.LogError($" File Rejected : Extension {extension} Not Allowed ");
                return null;  
            }

            // Locate the folder & create it if missing

            var UploadsFolder = Path.Combine(_environment.ContentRootPath, FolderName);
            Directory.CreateDirectory(UploadsFolder); // If Exists Ok , If Not He Will Create 


            // Make the name unique using a GUID.
            var StoredFileName = $" {Guid.NewGuid()}{FileName}";

            //  Build the full file path.
            var filePath = Path.Combine(UploadsFolder, StoredFileName);
            try
            {

                // Open a file stream (an unmanaged resource).
                using var FS = new FileStream(filePath, FileMode.Create, FileAccess.Write);

                // Copy the file into that stream.
                await fileStream.CopyToAsync(FS, ct);

                return StoredFileName; 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to Upload file: {FileName}"); 
                return null; 


            }


            // this is Method To Any File to Want Be Upload Not One 










        }
    }
}
