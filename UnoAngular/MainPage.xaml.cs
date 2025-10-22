using Microsoft.Web.WebView2.Core;

namespace UnoAngular;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();

        MyWebView.Loaded += async (s, e) =>
        {
            await MyWebView.EnsureCoreWebView2Async();
            await Task.Delay(1000);
            MyWebView.CoreWebView2.SetVirtualHostNameToFolderMapping("UnoNativeAssets", "WebContent", CoreWebView2HostResourceAccessKind.Allow);
            MyWebView.CoreWebView2.Navigate("http://UnoNativeAssets/index.html");
        };
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

    }

}
