using System.Windows;
using OpenVibe.Core;

namespace OpenVibe;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // The interface is in English, so numbers are too.
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        if (e.Args.Contains("--mcp")) { ShutdownMode = ShutdownMode.OnExplicitShutdown; _ = Mcp(e.Args); return; }
        DispatcherUnhandledException += (_, x) => { MessageBox.Show(x.Exception.Message, "OpenVibe", MessageBoxButton.OK, MessageBoxImage.Warning); x.Handled = true; };
        MainWindow = new MainWindow();
        MainWindow.Show();
    }

    async Task Mcp(string[] args)
    {
        var code = 0;
        try
        {
            var i = Array.IndexOf(args, "--vodka");
            var v = Vodka.Find(i >= 0 && i + 1 < args.Length ? args[i + 1] : Settings.Load().VodkaFolder) ?? throw new InvalidOperationException("Vodka folder not found.");
            await Task.Run(() => new McpServer(new Tools(v)).Run(Console.OpenStandardInput(), Console.OpenStandardOutput()));
        }
        catch (Exception x) { Console.Error.WriteLine(x.Message); code = 1; }
        Shutdown(code);
    }
}
