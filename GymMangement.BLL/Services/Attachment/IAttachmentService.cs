using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Attachment
{
    public interface IAttachmentService
    {

        Task<string?> UploadAsync(Stream fileStream , string FileName , string FolderName , CancellationToken ct = default);
        bool Delete(string FileName , string FolderName );
        (Stream Stream, string ContentType)? GetFile(string FileName, string FolderName); 
    }
}
