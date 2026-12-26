using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ElectronLikeWinForms;

public sealed class Form1 : Form
{
    private readonly WebView2 webView;

    public Form1()
    {
        Text = "Electron-like WinForms";
        Width = 1000;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        webView = new WebView2
        {
            Dock = DockStyle.Fill
        };

        Controls.Add(webView);
        Load += Form1_Load;
    }

    private async void Form1_Load(object? sender, EventArgs e)
    {
        await webView.EnsureCoreWebView2Async();

        webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

        var htmlPath = Path.Combine(Application.StartupPath, "ui", "index.html");
        if (!File.Exists(htmlPath))
        {
            throw new FileNotFoundException("The UI file was not found.", htmlPath);
        }

        webView.CoreWebView2.Navigate(new Uri(htmlPath).AbsoluteUri);
    }

    private void CoreWebView2_WebMessageReceived(
        object? sender,
        CoreWebView2WebMessageReceivedEventArgs e)
    {
        var message = e.TryGetWebMessageAsString();
        webView.CoreWebView2.PostWebMessageAsString($"C# received: {message}");
    }
}
