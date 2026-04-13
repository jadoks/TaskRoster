namespace TaskRoster.Pages;

public partial class TeamsPage : ContentPage
{
    public TeamsPage()
    {
        InitializeComponent();
    }

    private async void OnNotificationClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NotificationPage));
    }
}