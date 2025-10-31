using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

namespace Api.Services;

public class ObjectService
{
    private AmazonS3Client s3Client;
    private IOptions<S3Options> options;
    
    ObjectService(IOptions<S3Options> options)
    {
        this.options = options;
        instantiateStorage();
    }
    private void instantiateStorage()
    {
        s3Client = new AmazonS3Client(
            options.Value.AwsAccessKeyId,
            options.Value.AwsSecretAccessKey,
            new AmazonS3Config { ServiceURL = options.Value.AwsEndpointUrlS3, UseHttp = false }
        );
    }

    public async Task uploadObject(Stream content)
    {
        var bucketName = options.Value.BucketName;
        var putObjectRequest = new PutObjectRequest
        {
            BucketName = bucketName,
            Key = Guid.NewGuid().ToString(),
            InputStream = content,
            UseChunkEncoding = false,
        };

        var responsePut = await s3Client.PutObjectAsync(putObjectRequest);
    }

    public async Task<Stream> retrieveObject(string key)
    {
        var bucketName = options.Value.BucketName;
        var getRequest = new GetObjectRequest { BucketName = bucketName, Key = key };
        var responseGet = await s3Client.GetObjectAsync(getRequest);
        return responseGet.ResponseStream;
    }
}