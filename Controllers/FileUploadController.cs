using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using ZipUploadToSFTP.Interfaces;

namespace ZipUploadToSFTP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController(ISftpService sftpService) : ControllerBase
    {

        [HttpPost("upload")]
        // [RequestSizeLimit(500_000_000)] // 500 MB
        public async Task<IActionResult> Upload([FromForm] List<IFormFile> files)
        {
            string loannumber = "12345";

            if (files == null || files.Count == 0)
            {
                return BadRequest("No files received.");
            }

            string zipFileName =
                $"{loannumber}.zip";

            // STEP 1: Create ZIP in memory
            using var zipMemoryStream = new MemoryStream();

            using (var archive = new ZipArchive(zipMemoryStream, ZipArchiveMode.Create,true))
            {
                foreach (var file in files)
                {
                    if (file.Length <= 0)
                        continue;

                    var zipEntry = archive.CreateEntry(file.FileName, CompressionLevel.Optimal);

                    using var entryStream = zipEntry.Open();

                    using var fileStream = file.OpenReadStream();

                    await fileStream.CopyToAsync(entryStream);
                }
            }

            zipMemoryStream.Position = 0;

            // STEP 2: Upload ZIP to SFTP
            await sftpService.UploadZipToSftp(zipMemoryStream, zipFileName);

            return Ok(new
            {
                Message = "Files uploaded successfully",
                ZipName = zipFileName
            });
        }
           
    }
    }

