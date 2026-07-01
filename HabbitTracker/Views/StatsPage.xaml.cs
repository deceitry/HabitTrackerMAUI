using HabbitTracker.ViewModels;

namespace HabbitTracker.Views;

public partial class StatsPage : ContentPage
{
    private readonly StatsPageViewModel _viewModel;

    public StatsPage(StatsPageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadStatsCommand.ExecuteAsync(null);
    }
}
