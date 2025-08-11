using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System;

using Microsoft.Extensions.AI;
using Anthropic.SDK;
using Amazon.BedrockRuntime;
using Amazon;
using GenerativeAI;

IConfiguration config = new ConfigurationBuilder()
    .AddJsonFile("Properties/appsettings.json")
    .AddUserSecrets<Program>()
    .Build();

List<ChatMessage> messages = new List<ChatMessage>
{
    new ChatMessage(ChatRole.System, "You are a helpful assistant."),
    new ChatMessage(ChatRole.User, "What is AI?")
};

string llmProvider = config["LLMProvider"] ?? "OpenAI";

if (llmProvider == "OpenAI" || llmProvider == "Anthropic" || llmProvider == "Bedrock")
{
    var llmProviderInstance = llmProvider switch
    {
        "OpenAI" => Demo.ConsoleApp.Providers.OpenAIProvider.GetInstance(config),
        "Anthropic" => Demo.ConsoleApp.Providers.AnthropicProvider.GetInstance(config),
        "Bedrock" => Demo.ConsoleApp.Providers.BedrockProvider.GetInstance(config),
        _ => throw new NotSupportedException($"지원하지 않는 Provider입니다: {llmProvider}")
    };
    IChatClient chatClient = llmProviderInstance.ChatClient;
    ChatOptions chatOptions = llmProviderInstance.ChatOptions;
    var response = (await chatClient.GetResponseAsync(messages, chatOptions)).ToString();
    Console.WriteLine($"{llmProvider} Response: {response}");
}
else if (llmProvider == "Google")
{
    var google = Demo.ConsoleApp.Providers.GoogleAIProvider.GetInstance(config);
    GenerativeModel model = google.Model;
    var googleResponse = await model.GenerateContentAsync(messages.Last().ToString());
    Console.WriteLine($"Google AI Studio Response: {googleResponse}");
}
else
{
    Console.WriteLine($"지원하지 않는 Provider입니다: {llmProvider}");
    throw new NotSupportedException($"지원하지 않는 Provider입니다: {llmProvider}");
}
