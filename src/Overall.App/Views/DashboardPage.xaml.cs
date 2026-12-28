using Microsoft.UI.Xaml.Controls;

namespace Overall.App.Views;

public sealed partial class DashboardPage : Page
{
    public DashboardPage()
    {
        InitializeComponent();
        OverviewCards.ItemsSource = new[]
        {
            new OverviewCard(
                "Operating system",
                "Not available yet",
                "Windows version details will appear when system inventory is connected."),
            new OverviewCard(
                "Processor",
                "Not available yet",
                "Processor details will appear when a hardware data provider is implemented."),
            new OverviewCard(
                "Memory",
                "Not available yet",
                "Memory capacity and usage are not collected in this build."),
            new OverviewCard(
                "Storage",
                "Not available yet",
                "Storage inventory will appear when a hardware data provider is implemented.")
        };
    }
}

public sealed record OverviewCard(string Title, string Status, string Description);
