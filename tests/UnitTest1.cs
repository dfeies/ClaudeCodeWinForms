using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using System.Diagnostics;

namespace tests;

public class UITests
{
    private Application? _app;
    private UIA3Automation? _automation;
    private Window? _mainWindow;

    [SetUp]
    public void Setup()
    {
        _automation = new UIA3Automation();

        string appPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "..", "..", "app", "bin", "Debug", "net10.0-windows", "app.exe");

        if (!File.Exists(appPath))
        {
            Assert.Ignore($"Application not found at: {appPath}. Please build the app first.");
        }

        _app = Application.Launch(appPath);
        _mainWindow = _app.GetMainWindow(_automation, TimeSpan.FromSeconds(5));
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            _app?.Close();
        }
        catch
        {
            _app?.Kill();
        }
        finally
        {
            _app?.Dispose();
            _automation?.Dispose();
        }
    }

    [Test]
    public void MainWindow_ShouldLaunch()
    {
        Assert.That(_mainWindow, Is.Not.Null, "Main window should be found");
        Assert.That(_mainWindow!.IsAvailable, Is.True, "Main window should be available");
    }

    [Test]
    public void MainWindow_ShouldHaveCorrectTitle()
    {
        Assert.That(_mainWindow, Is.Not.Null);
        Assert.That(_mainWindow!.Title, Is.EqualTo("Form1"), "Main window should have title 'Form1'");
    }

    [Test]
    public void MainWindow_ShouldHaveCorrectSize()
    {
        Assert.That(_mainWindow, Is.Not.Null);

        var boundingRectangle = _mainWindow!.BoundingRectangle;

        Assert.That(boundingRectangle.Width, Is.GreaterThan(0), "Window width should be greater than 0");
        Assert.That(boundingRectangle.Height, Is.GreaterThan(0), "Window height should be greater than 0");
    }

    [Test]
    public void MainWindow_ShouldBeResizable()
    {
        Assert.That(_mainWindow, Is.Not.Null);
        Assert.That(_mainWindow!.Patterns.Transform.IsSupported, Is.True, "Window should support transform pattern (resize/move)");
    }

    [Test]
    public void MainWindow_ShouldBeCloseable()
    {
        Assert.That(_mainWindow, Is.Not.Null);
        Assert.That(_app, Is.Not.Null);

        int processId = _app!.ProcessId;

        _app.Close();

        System.Threading.Thread.Sleep(500);

        bool isProcessRunning = false;
        try
        {
            var process = Process.GetProcessById(processId);
            isProcessRunning = !process.HasExited;
        }
        catch (ArgumentException)
        {
            isProcessRunning = false;
        }

        Assert.That(isProcessRunning, Is.False, "Application should close when requested");
    }
}
