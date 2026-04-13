namespace TaskRoster.Pages;

public partial class NotificationPage : ContentPage
{
    public NotificationPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}