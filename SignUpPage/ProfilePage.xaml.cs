using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignUpPage;
[QueryProperty(nameof(PUsername), "username")]
[QueryProperty(nameof(PEmail), "email")]
[QueryProperty(nameof(PPassword), "password")]
public partial class ProfilePage : ContentPage
{
    public string PUsername { get; set; }
    public string PEmail { get; set; }
    private string PPassword { get; set; }
    public ProfilePage()
        {
            InitializeComponent();
        }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        UsernameDisplay.Text = $"Username: {PUsername}";
        EmailDisplay.Text = $"Email: {PEmail}";
    }
    private void Back_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("..");
    }
        
}
