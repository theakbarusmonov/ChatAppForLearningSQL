using System.Text;
using System.ClientModel;

using OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using ChatAppForLearningSQL.src;

// 1. Build configuration to retrieve user secrets.
var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string? key = config["Models:Token"];
string? model = config["Models:Name"];

// 2. Set up GitHub/Azure AI inference endpoint credentials and options.
var credentials = new ApiKeyCredential(key ?? throw new InvalidOperationException("Missing configuration Models:Token."));
var openAIOption = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.inference.ai.azure.com")
};

// 3. Initialize OpenAI Client and abstract it to the standard Microsoft.Extensions.AI Chat Client.
var openAIClient = new OpenAIClient(credentials, openAIOption);
var chatClient = openAIClient.AsChatClient(model ?? string.Empty);


// 4. Load the initial System Prompt defining the AI's persona and rules.
List<ChatMessage> messages = [
        new ChatMessage(ChatRole.System, ReadSystemPrompt()),
];

// 5. Display the introductory welcoming header to the user.
ConsoleUtilities.WriteWelcomingMessage();

// 6. Enter the continuous chat loop allowing repeated interactions.
while (true)
{
    // A. Display user prompt interface and capture input.
    ConsoleUtilities.WriteUserMessage();
    var userPrompt = Console.ReadLine();
    messages.Add(new ChatMessage(ChatRole.User, userPrompt ?? string.Empty));

    // B. Setup AI response interface.
    ConsoleUtilities.WriteAIAssistentMessage();
    Console.ForegroundColor = ConsoleColor.Magenta;

    StringBuilder response = new StringBuilder();

    // C. Stream the response directly to the console as it generates.
    await foreach (var update in chatClient.GetStreamingResponseAsync(messages))
    {
        Console.Write(update.Text);
        response.Append(update.Text);
    }
    Console.WriteLine();

    // D. Capture the finalized AI message into the chat history for context in future queries.
    messages.Add(new ChatMessage(ChatRole.Assistant, response.ToString()));
}

string ReadSystemPrompt()
{
    try
    {
        // Path adjusted to point to the SystemPrompt folder where the md file resides.
        // AppDomain.CurrentDomain.BaseDirectory ensures it finds it relative to the executable output path.
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemPrompt", "system-prompt.md");
        return File.ReadAllText(filePath);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error reading system prompt: {ex.Message}");
        throw;
    }
}