namespace ZipUploadToSFTP.Interfaces
{
    public interface ISftpService
    {
        Task UploadZipToSftp(Stream fileStream, string remoteFileName);
    }
}
