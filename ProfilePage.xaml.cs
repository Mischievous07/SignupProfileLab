namespace SignupProfileLab.Views;

[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Email), "email")]
public partial class ProfilePage : ContentPage
{
    public string Username
    {
        set => UsernameLabel.Text = $"Username: {value}";
    }

    public string Email
    {
        set => EmailLabel.Text = $"Email: {value}";
    }

    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//signup");
    }
}