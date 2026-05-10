using Microsoft.Extensions.Hosting;
using System.IO.Compression;
using ZipUploadToSFTP.Interfaces;

namespace ZipUploadToSFTP.Services
{
    // public class ZipService(ISftpService sftpService) : IZipService
    // {
    //    public async Task UploadFilesAsZipAsync()
    //    {
    //        string inputFolder = @"C:\InputFiles";

    //        string zipFileName = $"Batch_{DateTime.Now:yyyyMMddHHmmss}.zip";
    //        string tempZipPath = Path.Combine(Path.GetTempPath(), zipFileName);

    //        try
    //        {
    //            // STEP 1: Validate files
    //            var files = Directory.GetFiles(inputFolder);

    //            if (files.Length == 0)
    //            {
    //                Console.WriteLine("No files found.");
    //                return;
    //            }

    //            // STEP 2: Create ZIP
    //            CreateZipFile(files, tempZipPath);

    //            Console.WriteLine($"ZIP Created: {tempZipPath}");

    //            // STEP 3: Upload ZIP to SFTP

    //                            Console.WriteLine("Upload completed successfully.");
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine($"ERROR: {ex.Message}");
    //        }
    //        finally
    //        {
    //            // STEP 4: Cleanup temp ZIP
    //            if (File.Exists(tempZipPath))
    //            {
    //                File.Delete(tempZipPath);
    //            }
    //        }
    //    }

    //    private void CreateZipFile(string[] files, string zipPath)
    //    {
    //        if (File.Exists(zipPath))
    //        {
    //            File.Delete(zipPath);
    //        }

    //        using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);

    //        foreach (var file in files)
    //        {
    //            string fileName = Path.GetFileName(file);

    //            zip.CreateEntryFromFile(
    //                file,
    //                fileName,
    //                CompressionLevel.Optimal);

    //            Console.WriteLine($"Added to ZIP: {fileName}");
    //        }
    //    }

   //  }


}
