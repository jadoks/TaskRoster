namespace TaskRoster.Pages;

public partial class ManagerDashboardPage : ContentPage
{
    public ManagerDashboardPage()
    {
        InitializeComponent();
    }

    private async void OnNotificationClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NotificationPage));
    }
}