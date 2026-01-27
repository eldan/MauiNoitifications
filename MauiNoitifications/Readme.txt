Popup and Alert in Maui
-----------------------
In this project I will show how to popup messages in Maui applications.

We can use native components of Maui to show alerts and popups or from a 3rd party package that has more features.
We will use both methods in this demo.
The most popular 3rd party package is: Community ToolKit.
It includes lots of new Widgets: Popup, animations, effects, camera features, speech...

In this demo, I am using Community ToolKit for Pop up.

Installing
----------

Since Community ToolKit is an external package, it has many past release.
The latest one is the most recent one but it's not always the one who is suitable for the .net version we are using.
When installing from Nugets (the package manager in Visual Studio), remember to install the correct version - Visual Studio will help you find the correct version.

In MauiProgram.cs, you have to add the following line:
    using CommunityToolkit.Maui;
    ...
    ...
     .UseMauiApp<App>()
          .UseMauiCommunityToolkit() // <--- Add this line to enable Community Toolkit
          .ConfigureFonts(fonts =>
          {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
          });
    ...
    ...


Work with Messages/Popups will be asynchronous.
We can work with MVVM, but in this demo, I will keep it simple and work with code behind.
Keep in mind that the following project will ONLY WORK on actual devices or emulators since it uses native mobile features.


Examples in the Project
-----------------------
-Simple Native Message
-Simple Native Message with select options
-Simple Native Message with an input option
-Using MauiCommunityToolkit for showing a "Toast"
-Using MauiCommunityToolkit for showing a "Snake"
-Using MauiCommunityToolkit for showing a simple custom window Message
-Using MauiCommunityToolkit for showing a complex custom window Message. We use XAML to design the popup.

* Turnary operator is used here, example:
  var result = await DisplayAlert("Question?", "Choose an option", "Yes", "No") ? "You chose Yes" : "You chose No";
