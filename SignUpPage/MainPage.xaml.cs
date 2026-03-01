namespace SignUpPage
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Input_Clicked(object sender, EventArgs e)
        {
            if ((Username.Text != "") && (Emails.Text != "") && (Password.Text != "") && (Confirm.Text != ""))
            {
                if (Password.Text == Confirm.Text)
                {
                    var userData = new Dictionary<string, object>
                    {
                        {"username",$"{Username.Text}" },
                        {"email", $"{Emails.Text}" },
                        {"password", $"{Password.Text}" }
                    };
                    Shell.Current.GoToAsync(nameof(ProfilePage), userData);
                }
                else
                {
                    Error.Text = "Passwords do not match.";
                }
            }
            else
            {
                Error.Text = "Please fill out all fields.";
            }
        }
    }

}
