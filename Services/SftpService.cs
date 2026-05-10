using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Microsoft.Extensions.Options;
using Renci.SshNet;
using System.Runtime;
using System.Text;
using ZipUploadToSFTP.Interfaces;
using ZipUploadToSFTP.Models;

namespace ZipUploadToSFTP.Services
{
    public class SftpService(IAmazonSimpleSystemsManagement ssm, IOptions<SftpSettings> settings) : ISftpService
    {
        private readonly IAmazonSimpleSystemsManagement _ssm = ssm;

        private readonly SftpSettings _settings = settings.Value;

        public async Task UploadZipToSftp(Stream fileStream, string remoteFileName)
        {
            // STEP 1: Load PPK from Parameter Store
            string privateKeyContent = await GetPrivateKeyAsync();

            // STEP 2: Convert string to stream
            using var keyStream = new MemoryStream(Encoding.UTF8.GetBytes(privateKeyContent));

            // STEP 3: Create private key file
            var privateKey = new PrivateKeyFile(keyStream);

            // STEP 4: Create authentication method
            var authMethod = new PrivateKeyAuthenticationMethod(_settings.Username, privateKey);

            // STEP 5: Create connection info
            var connectionInfo = new Renci.SshNet.ConnectionInfo( _settings.Host, _settings.Port, _settings.Username, authMethod);

            // STEP 6: Connect to SFTP
            using var sftp = new SftpClient(connectionInfo);

            sftp.Connect();

            if (!sftp.IsConnected)
            {
                throw new Exception(
                    "Unable to connect to SFTP.");
            }

            // STEP 7: Upload file
            string remotePath = $"{_settings.RemoteFolder}/{remoteFileName}";

            fileStream.Position = 0;

            sftp.UploadFile(
                fileStream,
                remotePath,
                true);

            sftp.Disconnect();
        }

        

        private async Task<string> GetPrivateKeyAsync()
        {
            var request = new GetParameterRequest
            {
                Name = _settings.PrivateKeyParameterName,
                WithDecryption = true
            };

            var response = await _ssm.GetParameterAsync(request);

            return response.Parameter.Value;
        }
    }
}
