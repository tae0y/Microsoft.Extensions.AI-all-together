using Microsoft.Extensions.Configuration;
using GenerativeAI;

namespace Demo.ConsoleApp.Providers
{
    public class GoogleAIProvider
    {
        private static GoogleAIProvider? _instance;
        public static GoogleAIProvider GetInstance(IConfiguration config)
        {
            if (_instance == null)
            {
                _instance = new GoogleAIProvider(config);
            }
            return _instance;
        }

        public GenerativeModel Model { get; }
        public string ModelId { get; }

        private GoogleAIProvider(IConfiguration config)
        {
            ModelId = config["Google:ModelId"] ?? "gemma-3-27b-it";
            var apiKey = config["Google:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("Google API 키가 설정되어 있지 않습니다.");
            Model = new GoogleAi(apiKey).CreateGenerativeModel($"models/{ModelId}");
        }
    }
}
