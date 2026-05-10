namespace ZipUploadToSFTP.Models
{
    public class SftpSettings
    {
        public string Host { get; set; }

        public int Port { get; set; }

        public string Username { get; set; }

        public string RemoteFolder { get; set; }

        public string PrivateKeyParameterName { get; set; }
    }
}
