# C# Task Tracker

A small command-line task tracker built with C# and .NET. Tasks are saved as JSON on your machine, so they remain available between runs.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download) or later

## Run it

From the repository root, run commands from the project directory:

```sh
cd TaskTracker
dotnet run -- add "Try the task tracker"
dotnet run -- list
dotnet run -- complete 1
dotnet run -- delete 1
```

Use `dotnet run -- help` to see the available commands. The ID shown by `list` is the ID to pass to `complete` or `delete`. Task data is stored under your operating system's local application data directory, in a `TaskTracker/tasks.json` file.

To build without running:

```sh
dotnet build
```
