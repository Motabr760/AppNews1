using AppNews1.Pages;

namespace AppNews1;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new NewsHomePage());
    }
}