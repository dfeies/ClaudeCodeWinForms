# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a Windows Forms application template built with C# and .NET 10. The project is structured as a simple two-project solution:
- `app/` - The WinForms application
- `tests/` - NUnit test project with FlaUI.UIA3 support for UI automation

## Build and Test Commands

```bash
# Build the entire solution
dotnet build

# Build just the app
dotnet build app/app.csproj

# Run the application
dotnet run --project app/app.csproj

# Run all tests
dotnet test

# Run tests from the tests directory
cd tests
dotnet test

# Run a specific test
dotnet test --filter "FullyQualifiedName~TestName"
```

## Architecture

### Project Structure
- **app/app.csproj** - .NET 10 Windows Forms application with:
  - Target: `net10.0-windows`
  - OutputType: `WinExe`
  - Nullable reference types enabled
  - Implicit usings enabled

- **tests/tests.csproj** - NUnit test project with:
  - Target: `net10.0`
  - NUnit 4.3.2 framework
  - FlaUI.UIA3 5.0.0 for Windows UI automation
  - Latest C# language version

### Solution File
The project uses the newer `.slnx` format (XML-based solution file) rather than the traditional `.sln` format.

### UI Testing with FlaUI
The test project includes FlaUI.UIA3 for UI automation testing. UI tests can:
- Launch the application programmatically
- Interact with UI elements using UIA3 automation
- Validate UI behavior end-to-end
- Gracefully handle missing application executables

When writing UI tests, the application executable is typically located at:
`app/bin/Debug/net10.0-windows/app.exe` (or corresponding path for Release builds)
