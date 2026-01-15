---
name: winforms
description: Work with Windows Forms applications in .NET 10. Use when building WinForms UI, creating controls, handling events, designing forms, writing UI tests with FlaUI, or working with Windows-specific desktop application features.
allowed-tools: Read, Write, Edit, Bash, Grep, Glob
---

# Windows Forms Development

This skill provides guidance for working with Windows Forms applications in this .NET 10 project.

## Project Structure

This repository uses a two-project solution:
- **app/** - The Windows Forms application (target: net10.0-windows)
- **tests/** - NUnit test project with FlaUI.UIA3 for UI automation (target: net10.0)

The solution uses the newer `.slnx` format (XML-based) rather than traditional `.sln`.

## Build and Run Commands

```bash
# Build the entire solution
dotnet build

# Build just the app
dotnet build app/app.csproj

# Run the application
dotnet run --project app/app.csproj

# Run all tests
dotnet test

# Run a specific test
dotnet test --filter "FullyQualifiedName~TestName"
```

## Windows Forms Best Practices

### Form Design
- Use the Designer for layout when possible (.Designer.cs files)
- Keep business logic separate from UI code
- Use meaningful names for controls (e.g., `btnSubmit`, `txtUserName`, `lblStatus`)
- Set `AutoScaleMode = Dpi` for proper high-DPI support

### Event Handling
- Prefer event handlers in the main form class
- Use async/await for long-running operations to keep UI responsive
- Always update UI on the UI thread using `Invoke()` or `BeginInvoke()` when needed

### Layout and Anchoring
- Use `Anchor` and `Dock` properties for responsive layouts
- Consider `TableLayoutPanel` and `FlowLayoutPanel` for complex layouts
- Test forms at different window sizes and DPI settings

## UI Testing with FlaUI

This project includes FlaUI.UIA3 5.0.0 for Windows UI automation testing.

### Basic FlaUI Test Pattern

```csharp
[Test]
public void TestExample()
{
    using var app = Application.Launch("app/bin/Debug/net10.0-windows/app.exe");
    using var automation = new UIA3Automation();
    var window = app.GetMainWindow(automation);

    // Find and interact with controls
    var button = window.FindFirstDescendant(cf => cf.ByAutomationId("btnSubmit"));
    button.Click();

    // Assert results
    var label = window.FindFirstDescendant(cf => cf.ByAutomationId("lblResult"));
    Assert.That(label.Name, Is.EqualTo("Expected Text"));
}
```

### UI Testing Tips
- Application executable path: `app/bin/Debug/net10.0-windows/app.exe`
- Set `AutomationId` properties on controls for reliable test selectors
- Use `FindFirstDescendant` with `ConditionFactory` for finding controls
- Always dispose of Application and Automation objects
- Handle cases where the executable might not exist gracefully

### Common FlaUI Selectors
- `ByAutomationId(string id)` - Most reliable, use when possible
- `ByName(string name)` - Match control text/name
- `ByClassName(string className)` - Match by control type
- `ByControlType(ControlType type)` - Match by UIA control type

## Common WinForms Tasks

### Adding a New Form
1. Right-click project -> Add -> Form (Windows Forms)
2. Design the form in the Designer
3. Add event handlers and logic in the code-behind
4. Show the form using `new FormName().ShowDialog()` or `.Show()`

### Working with Controls
- TextBox: Use `.Text` property for value
- Button: Handle `.Click` event
- Label: Update `.Text` property
- CheckBox/RadioButton: Use `.Checked` property
- ComboBox/ListBox: Use `.Items` collection and `.SelectedItem`

### Data Binding
```csharp
// Simple binding
textBox.DataBindings.Add("Text", dataSource, "PropertyName");

// BindingSource for complex scenarios
var bindingSource = new BindingSource { DataSource = myList };
dataGridView.DataSource = bindingSource;
```

### Threading and UI Updates
```csharp
// Update UI from background thread
if (InvokeRequired)
{
    Invoke(() => label.Text = "Updated");
}
else
{
    label.Text = "Updated";
}
```

## Project Configuration

### app.csproj Key Settings
- `OutputType`: WinExe (Windows application, no console)
- `TargetFramework`: net10.0-windows
- `UseWindowsForms`: true
- `Nullable`: enable
- `ImplicitUsings`: enable

### tests.csproj Key Settings
- `TargetFramework`: net10.0 (not windows-specific)
- NUnit 4.3.2 framework
- FlaUI.UIA3 5.0.0
- Latest C# language version

## Troubleshooting

### UI Tests Failing
- Ensure app is built before running tests
- Check that application executable path is correct
- Verify controls have `AutomationId` set
- Use FlaUI Inspector tool to debug control properties

### High DPI Issues
- Set `AutoScaleMode = Dpi` on forms
- Test at different DPI settings (125%, 150%, 200%)
- Avoid hard-coded sizes when possible

### Designer Issues
- If Designer won't load, check for compilation errors
- Ensure Form class inherits from `System.Windows.Forms.Form`
- Check that InitializeComponent() is called in constructor

## Additional Resources

For more project-specific details, refer to the CLAUDE.md file in the repository root.
