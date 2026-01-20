

using CommunityToolkit.Maui.Views;

namespace MauiNoitifications;

public partial class MyPopup : Popup
{
  public MyPopup()
  {
    InitializeComponent();
  }

  private void Close_Clicked(object sender, EventArgs e)
  {
    Close();   // closes the popup
  }
}
