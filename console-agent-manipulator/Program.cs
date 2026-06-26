using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

// 1. Point to the live OpenAI cloud using an environment variable key
// Make sure you have run: export OPENAI_API_KEY="your-real-key"
var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();
var openAIClient = new OpenAIClient(
    configuration["OPENAI_API_KEY"]
);

// 2. Get a live cloud model client (like gpt-4o-mini) and cast it
IChatClient chatClient = openAIClient
    .GetChatClient("gpt-4o-mini") 
    .AsIChatClient();

// 3. Define your MAF Agent (Exactly the same as before!)
AIAgent shippingAgent = chatClient.AsAIAgent(
    name: "ShippingCoordinator",
    instructions: "You calculate shipping restrictions based on dimensions and locations."
);

// 4. Run your workflow within a stateful session
AgentSession session = await shippingAgent.CreateSessionAsync();
var result = await shippingAgent.RunAsync("Calculate the route for Package A.", session);

Console.WriteLine($"[Cloud Agent Response]:\n{result}");