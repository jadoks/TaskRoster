using TaskRoster.Pages;

namespace TaskRoster;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new SignInPage());
    }
}