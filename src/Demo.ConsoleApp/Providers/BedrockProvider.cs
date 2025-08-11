using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Amazon.BedrockRuntime;
using Amazon;

namespace Demo.ConsoleApp.Providers
{
    public class BedrockProvider
    {
        private static BedrockProvider? _instance;
        public static BedrockProvider GetInstance(IConfiguration config)
        {
            if (_instance == null)
            {
                _instance = new BedrockProvider(config);
            }
            return _instance;
        }

        public IChatClient ChatClient { get; }
        public ChatOptions ChatOptions { get; }

        private BedrockProvider(IConfiguration config)
        {
            var modelId = config["Bedrock:ModelId"] ?? "amazon.nova-micro-v1:0";
            var accessKey = config["Bedrock:AccessKey"];
            var secretKey = config["Bedrock:SecretAccessKey"];
            var apiKey = config["Bedrock:ApiKey"];
            if (string.IsNullOrEmpty(accessKey) || string.IsNullOrEmpty(secretKey) || string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("Bedrock API 키가 설정되어 있지 않습니다.");
            ChatClient = new AmazonBedrockRuntimeClient(
                awsAccessKeyId: accessKey,
                awsSecretAccessKey: secretKey,
                region: RegionEndpoint.USEast1
            ).AsIChatClient();
            ChatOptions = new ChatOptions
            {
                ModelId = modelId,
                MaxOutputTokens = 512
            };
        }
    }
}
