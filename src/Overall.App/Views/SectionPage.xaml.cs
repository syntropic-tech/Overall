using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Overall.App.Views;

public sealed partial class SectionPage : Page
{
    public SectionPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        if (e.Parameter is not SectionPageContent content)
        {
            throw new ArgumentException("Section page navigation requires section content.", nameof(e));
        }

        SectionTitle.Text = content.Title;
        SectionDescription.Text = content.Description;
    }
}

public sealed record SectionPageContent(string Title, string Description);
