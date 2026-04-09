using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OpenAI.Responses;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var apiKey = config["OPENAI_API_KEY"]
    ?? throw new InvalidOperationException(
        "OPENAI_API_KEY user secret not set. Run: dotnet user-secrets set OPENAI_API_KEY <your-key>");

ResponsesClient client = new(apiKey: apiKey);
List<ResponseItem> conversationHistory = [];

var (singlePrompt, showHelp, argumentError) = ParseCommandLineArguments(args);

if (showHelp)
{
    PrintUsage();
    return;
}

if (argumentError is not null)
{
    Console.Error.WriteLine(argumentError);
    Console.Error.WriteLine();
    PrintUsage();
    return;
}

// ── Tool definitions ──────────────────────────────────────────────────────────

ResponseTool listFilesTool = ResponseTool.CreateFunctionTool(
    functionName: "list_files",
    functionParameters: BinaryData.FromBytes("""{"type":"object","properties":{},"required":[]}"""u8.ToArray()),
    strictModeEnabled: false,
    functionDescription: "Lists all files and directories in the current folder recursively.");

ResponseTool readFileTool = ResponseTool.CreateFunctionTool(
    functionName: "read_file",
    functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "file_name": { "type": "string", "description": "Path to the file to read." }
            },
            "required": ["file_name"]
        }
        """u8.ToArray()),
    strictModeEnabled: false,
    functionDescription: "Returns the text content of a file.");

ResponseTool createOrUpdateFileTool = ResponseTool.CreateFunctionTool(
    functionName: "create_or_update_file",
    functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "file_name": { "type": "string", "description": "Path to the file to create or update." },
                "content":   { "type": "string", "description": "The entire content to write to the file." }
            },
            "required": ["file_name", "content"]
        }
        """u8.ToArray()),
    strictModeEnabled: false,
    functionDescription: "Creates a new file or overwrites an existing file with the supplied content.");

ResponseTool executeInTerminalTool = ResponseTool.CreateFunctionTool(
    functionName: "execute_in_terminal",
    functionParameters: BinaryData.FromBytes("""
        {
            "type": "object",
            "properties": {
                "command": { "type": "string", "description": "Shell command to execute in the terminal." }
            },
            "required": ["command"]
        }
        """u8.ToArray()),
    strictModeEnabled: false,
    functionDescription: "Executes a shell command in the current folder after explicit user confirmation in the console.");

// ── Tool implementations ──────────────────────────────────────────────────────

static string ListFiles()
{
    var entries = Directory
        .EnumerateFileSystemEntries(".", "*", SearchOption.AllDirectories)
        .Select(p => Path.GetRelativePath(".", p))
        .OrderBy(p => p);
    return string.Join("\n", entries);
}

static string ReadFile(string fileName)
{
    if (!File.Exists(fileName))
        return $"Error: file '{fileName}' not found.";
    return File.ReadAllText(fileName);
}

static string CreateOrUpdateFile(string fileName, string content)
{
    var dir = Path.GetDirectoryName(fileName);
    if (!string.IsNullOrEmpty(dir))
        Directory.CreateDirectory(dir);
    File.WriteAllText(fileName, content);
    return $"File '{fileName}' written successfully.";
}

static bool PromptForCommandExecution(string command)
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("  [approval] The assistant wants to run this command:");
        Console.WriteLine($"  {command}");
        Console.Write("  Execute it? [y/N]: ");

        string? response = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(response))
            return false;

        response = response.Trim();

        if (response.Equals("y", StringComparison.OrdinalIgnoreCase)
            || response.Equals("yes", StringComparison.OrdinalIgnoreCase))
            return true;

        if (response.Equals("n", StringComparison.OrdinalIgnoreCase)
            || response.Equals("no", StringComparison.OrdinalIgnoreCase))
            return false;

        Console.WriteLine("  Please answer 'y' or 'n'.");
    }
}

static string ExecuteInTerminal(string command)
{
    if (!PromptForCommandExecution(command))
        return "Command execution cancelled by user.";

    try
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "/bin/zsh",
            WorkingDirectory = Directory.GetCurrentDirectory(),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        startInfo.ArgumentList.Add("-lc");
        startInfo.ArgumentList.Add(command);

        using Process process = new() { StartInfo = startInfo };

        process.Start();

        string standardOutput = process.StandardOutput.ReadToEnd();
        string standardError = process.StandardError.ReadToEnd();

        process.WaitForExit();

        var result = new StringBuilder();
        result.AppendLine($"Exit code: {process.ExitCode}");

        if (!string.IsNullOrWhiteSpace(standardOutput))
        {
            result.AppendLine("STDOUT:");
            result.AppendLine(standardOutput.TrimEnd());
        }

        if (!string.IsNullOrWhiteSpace(standardError))
        {
            result.AppendLine("STDERR:");
            result.AppendLine(standardError.TrimEnd());
        }

        return result.ToString().TrimEnd();
    }
    catch (Exception ex)
    {
        return $"Error executing command: {ex.Message}";
    }
}

static string DispatchToolCall(string name, string arguments)
{
    using JsonDocument json = JsonDocument.Parse(arguments.Length > 0 ? arguments : "{}");
    return name switch
    {
        "list_files"           => ListFiles(),
        "read_file"            => ReadFile(json.RootElement.GetProperty("file_name").GetString()!),
        "create_or_update_file" => CreateOrUpdateFile(
                                       json.RootElement.GetProperty("file_name").GetString()!,
                                       json.RootElement.GetProperty("content").GetString()!),
        "execute_in_terminal"  => ExecuteInTerminal(json.RootElement.GetProperty("command").GetString()!),
        _                      => $"Error: unknown tool '{name}'."
    };
}

static (string? Prompt, bool ShowHelp, string? ErrorMessage) ParseCommandLineArguments(string[] arguments)
{
    string? prompt = null;

    for (var index = 0; index < arguments.Length; index++)
    {
        string argument = arguments[index];

        if (argument is "--help" or "-h")
            return (null, true, null);

        if (argument is "--prompt" or "-p")
        {
            if (prompt is not null)
                return (null, false, "The --prompt flag can only be specified once.");

            if (index + 1 >= arguments.Length)
                return (null, false, "Missing value for --prompt.");

            prompt = arguments[++index];

            if (string.IsNullOrWhiteSpace(prompt))
                return (null, false, "The --prompt value must not be empty.");

            continue;
        }

        const string longPromptPrefix = "--prompt=";
        const string shortPromptPrefix = "-p=";

        if (argument.StartsWith(longPromptPrefix, StringComparison.Ordinal))
        {
            if (prompt is not null)
                return (null, false, "The --prompt flag can only be specified once.");

            prompt = argument[longPromptPrefix.Length..];

            if (string.IsNullOrWhiteSpace(prompt))
                return (null, false, "The --prompt value must not be empty.");

            continue;
        }

        if (argument.StartsWith(shortPromptPrefix, StringComparison.Ordinal))
        {
            if (prompt is not null)
                return (null, false, "The --prompt flag can only be specified once.");

            prompt = argument[shortPromptPrefix.Length..];

            if (string.IsNullOrWhiteSpace(prompt))
                return (null, false, "The --prompt value must not be empty.");

            continue;
        }

        return (null, false, $"Unknown argument '{argument}'.");
    }

    return (prompt, false, null);
}

static void PrintUsage()
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  dotnet run");
    Console.WriteLine("  dotnet run -- --prompt \"Explain how this project works\"");
}

async Task RunConversationTurnAsync(string userInput, bool showAssistantLabel)
{
    conversationHistory.Add(ResponseItem.CreateUserMessageItem(userInput));

    // Agentic loop: keep going while the model wants to call tools.
    while (true)
    {
        CreateResponseOptions options = new()
        {
            Model = "gpt-5.4",
            StoredOutputEnabled = false,
            StreamingEnabled = true,
            Instructions = """
                You are a helpful assistant that provides concise and accurate answers to coding questions.
                You have access to file-system tools to read and write files when needed.
                You can also request terminal command execution, but each command requires explicit user approval in the console before it runs.
                Do NOT answer any questions that are not related to programming or software development.
                """,
            Tools = { listFilesTool, readFileTool, createOrUpdateFileTool, executeInTerminalTool },
        };

        foreach (var item in conversationHistory)
            options.InputItems.Add(item);

        var assistantText = new StringBuilder();
        var completedFunctionCalls = new List<FunctionCallResponseItem>();

        if (showAssistantLabel)
            Console.Write("Assistant: ");

        await foreach (StreamingResponseUpdate update in client.CreateResponseStreamingAsync(options))
        {
            if (update is StreamingResponseOutputTextDeltaUpdate textDelta)
            {
                Console.Write(textDelta.Delta);
                assistantText.Append(textDelta.Delta);
            }
            else if (update is StreamingResponseOutputItemDoneUpdate itemDone
                     && itemDone.Item is FunctionCallResponseItem completedCall)
            {
                completedFunctionCalls.Add(completedCall);
            }
        }

        Console.WriteLine();

        if (assistantText.Length > 0)
            conversationHistory.Add(ResponseItem.CreateAssistantMessageItem(assistantText.ToString()));

        if (completedFunctionCalls.Count == 0)
            break;

        foreach (var call in completedFunctionCalls)
        {
            Console.WriteLine($"  [tool] {call.FunctionName}({call.FunctionArguments})");
            string result = DispatchToolCall(call.FunctionName, call.FunctionArguments.ToString());

            conversationHistory.Add(call);
            conversationHistory.Add(ResponseItem.CreateFunctionCallOutputItem(call.CallId, result));
        }

        Console.WriteLine();
    }
}

// ── Chat loop ─────────────────────────────────────────────────────────────────

if (singlePrompt is not null)
{
    await RunConversationTurnAsync(singlePrompt, showAssistantLabel: false);
}
else
{
    Console.WriteLine("Simple ChatBot — OpenAI Responses API");
    Console.WriteLine("Type 'exit' to quit.");
    Console.WriteLine();

    while (true)
    {
        Console.Write("You: ");
        string? userInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(userInput) || userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
            break;

        await RunConversationTurnAsync(userInput, showAssistantLabel: true);
        Console.WriteLine();
    }
}
