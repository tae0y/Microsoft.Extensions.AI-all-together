using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

namespace Demo.ConsoleApp.Providers
{
    public class OpenAIProvider
    {
        private static OpenAIProvider? _instance;
        public static OpenAIProvider GetInstance(IConfiguration config)
        {
            if (_instance == null)
            {
                _instance = new OpenAIProvider(config);
            }
            return _instance;
        }

        public IChatClient ChatClient { get; }
        public ChatOptions ChatOptions { get; }

        private OpenAIProvider(IConfiguration config)
        {
            var modelId = config["OpenAI:ModelId"] ?? "gpt-4o-mini";
            var apiKey = config["OpenAI:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("OpenAI API 키가 설정되어 있지 않습니다.");
            ChatClient = new OpenAI.Chat.ChatClient(modelId, apiKey).AsIChatClient();
            ChatOptions = new ChatOptions
            {
                ModelId = modelId,
                MaxOutputTokens = 512
            };
        }
    }
}
