using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
namespace MauiNoitifications
{

  public partial class MainPage : ContentPage
  {
    public MainPage()
    {
      InitializeComponent();
    }

    public async void butNotification1_Clicked(object sender, EventArgs e)
    {
      await DisplayAlert("Alert!!!", "You Pressed Something", "Sababa");
    }

    public async void butNotification2_Clicked(object sender, EventArgs e)
    {
      string result = await DisplayActionSheet("Select City", "Cancel", null, "TelAviv", "Natanya", "Raanana", "Paris");
      lblMessage.Text = result;
    }

    public async void butNotification3_Clicked(object sender, EventArgs e)
    {
      string result = await DisplayPromptAsync("Input Needed", "Please enter your name:", "OK", "Cancel", "Enter Name Here");
      lblMessage.Text = result;
    }

    public async void butNotification4_Clicked(object sender, EventArgs e)
    {
      // With CommunityToolkit.Maui (on .net 9 try version 11 or 12)
      // Only works on mobile
      await Toast.Make("Hello").Show();
    }
    public async void butNotification5_Clicked(object sender, EventArgs e)
    {
      // With CommunityToolkit.Maui (on .net 9 try version 11 or 12)
      // Only works on mobile
      //await Toast.Make("Hello").Show();
      await Snackbar.Make("Hello").Show();
    }

    public async void butNotification6_Clicked(object sender, EventArgs e)
    {
      // With CommunityToolkit.Maui (on .net 9 try version 11 or 12)
      // Only works on mobile
      var popup = new MyPopup();
      await this.ShowPopupAsync(popup);
    }

    public async void butNotification7_Clicked(object sender, EventArgs e)
    {
      // With CommunityToolkit.Maui (on .net 9 try version 11 or 12)
      // Only works on mobile
      var popup = new MyPopup2();
      var result = await this.ShowPopupAsync(popup);

      lblMessage.Text = (string)(result ?? "No result returned"); // this kind of writing is Turnary operator
    }

  }
}
