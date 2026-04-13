namespace TaskRoster.Pages;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        Application.Current!.MainPage = new AppShell();
        await Task.CompletedTask;
    }

    private async void OnLoginTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }
}