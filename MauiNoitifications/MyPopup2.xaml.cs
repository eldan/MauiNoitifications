

using CommunityToolkit.Maui.Views;

namespace MauiNoitifications;

public partial class MyPopup2 : Popup
{
  public MyPopup2()
  {
    InitializeComponent();
  }

  private void City_Clicked(object sender, EventArgs e)
  {
    var button = (Button)sender;
    Close(button.Text);   // return the selected city
  }



  private void Cancel_Clicked(object sender, EventArgs e)
  {
    Close(null);          // return nothing
  }

}
