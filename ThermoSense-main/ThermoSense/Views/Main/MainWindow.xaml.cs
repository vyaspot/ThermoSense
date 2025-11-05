using Microsoft.Extensions.DependencyInjection;

using System.Windows;

using ThermoSense.Notifications;
using ThermoSense.ViewModels.Main;

namespace ThermoSense.Views.Main;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = App.Services.GetRequiredService<MainViewModel>();

        if (DataContext is MainViewModel vm)
        {
            vm.SideContentChangedEvent += (s, e) =>
            {
                RecalculateLayout(ActualWidth, ActualHeight);
            };
        }
    }

    private void Root_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        RecalculateLayout(e.NewSize.Width, e.NewSize.Height);
    }

    private void RecalculateLayout(double totalWidth, double totalHeight)
    {
        const double MinMainContentWidth = 500;

        double ribbonHeight = RibbonHost.ActualHeight;
        double statusBarHeight = StatusBarHost.ActualHeight;

        if (DataContext is MainViewModel vm)
        {
            double sideBarWidth = vm.SideContentWidth;
            double borderThreshold = vm.BorderThreshold;

            if (vm.SideContent == null)
                sideBarWidth = 0.0;

            double remainingWidthWithoutSidebar = totalWidth - sideBarWidth - borderThreshold;
            bool collapse = remainingWidthWithoutSidebar < MinMainContentWidth;

            SideContentGrid.Width = collapse
                ? new GridLength(0)
                : new GridLength(sideBarWidth);

            SideContentArea.Visibility = collapse
                ? Visibility.Collapsed
                : Visibility.Visible;

            double contentHeight = totalHeight - (ribbonHeight + statusBarHeight + 190);

            double contentWidth = collapse
                ? totalWidth - borderThreshold
                : totalWidth - sideBarWidth - borderThreshold;

            vm.UpdateAvailableSize(contentWidth, contentHeight);
            Messenger.Instance.Publish(new ContentWidowSize(contentWidth, contentHeight));
        }
    }
}