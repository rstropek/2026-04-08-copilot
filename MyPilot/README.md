# MyPilot

MyPilot is a simple C# console chatbot built with the OpenAI Responses API. It supports streaming responses, keeps conversation history across turns, and can use local tools to list files, read files, create or update files, and execute terminal commands with user approval.

## Features

- Console-based chat interface
- Streaming assistant responses
- Persistent in-memory conversation history during the session
- Tool calling with local file-system operations
- Terminal command execution with explicit console confirmation
- OpenAI API key loaded from .NET user secrets

## Requirements

- .NET 10 SDK
- An OpenAI API key

## Installation

1. Restore dependencies:

```bash
dotnet restore
```

2. Set your OpenAI API key using user secrets:

```bash
dotnet user-secrets set OPENAI_API_KEY <your-key>
```

## Running the Project

```bash
dotnet run
```

When the application starts, you can type coding-related questions into the console.
Type `exit` to quit.

For one-shot usage, pass the prompt on the command line:

```bash
dotnet run -- --prompt "List the files in this project"
```

In this mode, the application processes the prompt once and exits.

## How It Works

The application:

1. Loads `OPENAI_API_KEY` from .NET user secrets
2. Creates an `OpenAI.Responses.ResponsesClient`
3. Registers four tools:
   - `list_files`
   - `read_file`
   - `create_or_update_file`
   - `execute_in_terminal`
4. Streams model output to the console
5. Asks for approval in the console before any terminal command is executed
6. Executes tool calls locally and feeds results back into the conversation

## Project Structure

- `Program.cs` — main application logic and tool handling
- `MyPilot.csproj` — project configuration and NuGet dependencies

## Dependencies

- `OpenAI` (2.10.0)
- `Microsoft.Extensions.Configuration.UserSecrets` (10.0.0)

## Notes

- The project is currently configured for `net10.0`.
- The assistant is intended only for programming and software-development questions.
- File-system tools operate relative to the project directory.
- Terminal commands run in the project directory and require an explicit `y` or `yes` confirmation in the console.

## License

Add your preferred license information here.
