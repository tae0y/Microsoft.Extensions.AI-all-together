using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Anthropic.SDK;

namespace Demo.ConsoleApp.Providers
{
    public class AnthropicProvider
    {
        private static AnthropicProvider? _instance;
        public static AnthropicProvider GetInstance(IConfiguration config)
        {
            if (_instance == null)
            {
                _instance = new AnthropicProvider(config);
            }
            return _instance;
        }

        public IChatClient ChatClient { get; }
        public ChatOptions ChatOptions { get; }

        private AnthropicProvider(IConfiguration config)
        {
            var modelId = config["Anthropic:ModelId"] ?? Anthropic.SDK.Constants.AnthropicModels.Claude3Haiku;
            var apiKey = config["Anthropic:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("Anthropic API 키가 설정되어 있지 않습니다.");
            ChatClient = new AnthropicClient(apiKey).Messages;
            ChatOptions = new ChatOptions
            {
                ModelId = modelId,
                MaxOutputTokens = 512
            };
        }
    }
}
