# WinForms Claude Code

Template app using Windows Forms, C#, .NET 10.
The app is set up for easy Claude Code usage: includes unit tests, UI tests with FlaUI.UIA3 automation, and more.

## Features

- **Unit Tests**: Using NUnit framework
- **UI Tests**: Using FlaUI.UIA3 for Windows UI automation
- **Claude Code Ready**: Configured for seamless AI-assisted development

## Set up project

Unit tests are using NUnit.
UI tests are using FlaUI.UIA3.

```bash
# list new templates: dotnet new list
# help: dotnet new winforms -h
dotnet new winforms -n app -o app -f net10.0
dotnet new nunit -n tests -o tests -f net10.0

# Add FlaUI.UIA3 package for UI tests
cd tests
dotnet add package FlaUI.UIA3
```

## Running Tests

UI tests automatically interact with the application using FlaUI.UIA3, so you just need to ensure the application is built:

```bash
cd tests
# Run tests using dotnet CLI
dotnet test
```

The UI test suite will:
- Launch the application before running tests
- Validate UI interactions using FlaUI.UIA3
- Close the application after tests complete
- Skip tests gracefully if the application executable is not found

## VSCode Keyboard Shortcuts

- Ctrl+Shift+B : Build project
- Ctrl+; A : Run all tests
- F5: Run with debugging
