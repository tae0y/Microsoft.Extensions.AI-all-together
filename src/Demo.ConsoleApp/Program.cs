using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System;

using Microsoft.Extensions.AI;
using Anthropic.SDK;
using Amazon.BedrockRuntime;
using Amazon;
using GenerativeAI;

class Program
{
    static IConfiguration config = new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

    static async Task Main(string[] args)
    {
        List<ChatMessage> messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, "You are a helpful assistant."),
            new ChatMessage(ChatRole.User, "What is AI?")
        };

        // OpenAI
        Console.WriteLine("----------------------------------------------------------------------------------------");
        var openAIModelName = "gpt-4o-mini";
        Microsoft.Extensions.AI.IChatClient openAIClient = getOpenAIChatClient(openAIModelName);
        ChatOptions openAIOptions = new()
        {
            ModelId = openAIModelName,
            MaxOutputTokens = 512,
        };
        var openAIResponse = await openAIClient.GetResponseAsync(messages, openAIOptions);
        Console.WriteLine($"OpenAI Response: {openAIResponse}");

        // Anthropic.SDK
        Console.WriteLine("\n\n----------------------------------------------------------------------------------------");
        Microsoft.Extensions.AI.IChatClient anthropicSDKClient = getAnthropicSDKChatClient();
        ChatOptions anthropicSDKOptions = new()
        {
            ModelId = Anthropic.SDK.Constants.AnthropicModels.Claude3Haiku,
            MaxOutputTokens = 512,
        };
        var anthropicSDKResponse = await anthropicSDKClient.GetResponseAsync(messages, anthropicSDKOptions);
        Console.WriteLine($"AnthropicSDK Response: {anthropicSDKResponse}");

        // Anthropic
        Console.WriteLine("\n\n----------------------------------------------------------------------------------------");
        Microsoft.Extensions.AI.IChatClient anthropicClient = getAnthropicChatClient();
        ChatOptions anthropicOptions = new()
        {
            ModelId = Anthropic.SDK.Constants.AnthropicModels.Claude3Haiku,
            MaxOutputTokens = 512,
        };
        var anthropicResponse = await anthropicClient.GetResponseAsync(messages, anthropicOptions);
        Console.WriteLine($"Anthropic Response: {anthropicResponse}");

        // Bedrock
        Console.WriteLine("\n\n----------------------------------------------------------------------------------------");
        Microsoft.Extensions.AI.IChatClient bedrockClient = getBedrockChatClient();
        ChatOptions bedrockOptions = new()
        {
            ModelId = "amazon.nova-micro-v1:0",
            MaxOutputTokens = 512,
        };
        var bedrockResponse = await bedrockClient.GetResponseAsync(messages, bedrockOptions);
        Console.WriteLine($"Bedrock Response: {bedrockResponse}");

        // Google - AI Studio
        Console.WriteLine("\n\n----------------------------------------------------------------------------------------");
        GenerativeAI.GenerativeModel googleAIStudioClient = getGoogleAIStudioChatClient();
        var googleAIResponse = await googleAIStudioClient.GenerateContentAsync(messages.Last().ToString());
        Console.WriteLine($"Google AI Studio Response: {googleAIResponse}");

        // Google - Vertex AI
        // Not Implemented
    }

    /// <summary>
    /// Get the OpenAI chat client
    /// </summary>
    private static Microsoft.Extensions.AI.IChatClient getOpenAIChatClient(string modelName)
    {
        var openaiKey = config["OpenAI:ApiKey"];
        if (string.IsNullOrEmpty(openaiKey))
        {
            throw new InvalidOperationException("OpenAI API 키가 설정되어 있지 않습니다.");
        }
        return new OpenAI.Chat.ChatClient(modelName, openaiKey).AsIChatClient();
    }

    /// <summary>
    /// Get the Anthropic chat client.
    /// </summary>
    /// <remarks>
    /// For detailed information about supported MEAI methods, refer to below the document.
    /// https://github.com/tghamm/Anthropic.SDK/blob/main/Anthropic.SDK/Messaging/MessagesEndpoint.ChatClient.cs#L18
    /// </remarks>
    private static Microsoft.Extensions.AI.IChatClient getAnthropicSDKChatClient()
    {
        var anthropicKey = config["Anthropic:ApiKey"];
        if (string.IsNullOrEmpty(anthropicKey))
        {
            throw new InvalidOperationException("Anthropic API 키가 설정되어 있지 않습니다.");
        }
        return new AnthropicClient(anthropicKey).Messages;
    }

    /// <summary>
    /// Get the Anthropic chat client.
    /// </summary>
    private static Microsoft.Extensions.AI.IChatClient getAnthropicChatClient()
    {
        var anthropicKey = config["Anthropic:ApiKey"];
        if (string.IsNullOrEmpty(anthropicKey))
        {
            throw new InvalidOperationException("Anthropic API 키가 설정되어 있지 않습니다.");
        }
        return new AnthropicClient(anthropicKey).Messages;
    }

    /// <summary>
    /// Get the Bedrock chat client.
    /// </summary>
    /// <remarks>
    /// Configure IAM user, and grant Bedrock permissions to the IAM user.
    /// Make sure to save accesskey, secretaccesskey, apikey when it poped-up.
    /// For more detailed information, refer to the AWS documentation.
    /// </remarks>
    private static Microsoft.Extensions.AI.IChatClient getBedrockChatClient()
    {
        var bedrockAccessKey = config["Bedrock:AccessKey"];
        var bedrockSecretAccessKey = config["Bedrock:SecretAccessKey"];
        var bedrockApiKey = config["Bedrock:ApiKey"];
        if (string.IsNullOrEmpty(bedrockAccessKey)
            || string.IsNullOrEmpty(bedrockSecretAccessKey)
            || string.IsNullOrEmpty(bedrockApiKey))
        {
            throw new InvalidOperationException("Bedrock API 키가 설정되어 있지 않습니다.");
        }
        return new AmazonBedrockRuntimeClient(
            awsAccessKeyId: bedrockAccessKey,
            awsSecretAccessKey: bedrockSecretAccessKey,
            region: RegionEndpoint.USEast1
        ).AsIChatClient();
    }

    /// <summary>
    /// Get the Google AI Studio chat client.
    /// </summary>
    private static GenerativeAI.GenerativeModel getGoogleAIStudioChatClient()
    {
        var googleApiKey = config["Google:ApiKey"];
        if (string.IsNullOrEmpty(googleApiKey))
        {
            throw new InvalidOperationException("Google API 키가 설정되어 있지 않습니다.");
        }
        return new GoogleAi(googleApiKey).CreateGenerativeModel("models/gemma-3-27b-it");
    }

}