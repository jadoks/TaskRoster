namespace TaskRoster.Pages;

public partial class SchedulePage : ContentPage
{
    public SchedulePage()
    {
        InitializeComponent();
    }

    private async void OnNotificationClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NotificationPage));
    }
}