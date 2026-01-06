using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OrderFileProcessor
{
    public class ProcessUploadedFile
    {
        private readonly ILogger _logger;

        public ProcessUploadedFile(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ProcessUploadedFile>();
        }

        [Function(nameof(ProcessUploadedFile))]
        public void Run(
            [BlobTrigger("uploads/{name}", Connection = "AzureWebJobsStorage")] byte[] myBlob,
            string name)
        {
            _logger.LogInformation($"Blob processed: {name}, Size: {myBlob.Length} bytes");
        }
    }
}
