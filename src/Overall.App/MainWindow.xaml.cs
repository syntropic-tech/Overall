using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Overall.App.Views;
using Windows.Graphics;

namespace Overall.App;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        AppWindow.Resize(new SizeInt32(1280, 800));
        RootNavigationView.SelectedItem = DashboardNavigationItem;

        if (ContentFrame.Content is null)
        {
            ContentFrame.Navigate(typeof(DashboardPage));
        }
    }

    private void OnNavigationSelectionChanged(
        NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItemContainer?.Tag is not string destination)
        {
            return;
        }

        switch (destination)
        {
            case "Dashboard":
                ContentFrame.Navigate(typeof(DashboardPage));
                break;
            case "SystemInformation":
                NavigateToSection(
                    "System Information",
                    "A read-only inventory of Windows and hardware details will be available when data providers are implemented.");
                break;
            case "Monitoring":
                NavigateToSection(
                    "Monitoring",
                    "Live hardware telemetry is not available yet. This section will display data after reliable monitoring providers are added.");
                break;
            case "Optimization":
                NavigateToSection(
                    "Optimization",
                    "Optimization features are not available in this build. Future changes will be clearly described and require confirmation.");
                break;
            case "Settings":
                NavigateToSection(
                    "Settings",
                    "Application preferences will be added here when they are needed.");
                break;
            default:
                throw new InvalidOperationException($"No page is registered for navigation destination '{destination}'.");
        }
    }

    private void NavigateToSection(string title, string description)
    {
        ContentFrame.Navigate(
            typeof(SectionPage),
            new SectionPageContent(title, description));
    }
}
