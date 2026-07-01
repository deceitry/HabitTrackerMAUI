using HabbitTracker.ViewModels;

namespace HabbitTracker.Views;

public partial class HabitDetailsPage : ContentPage
{
    private readonly HabitDetailsViewModel _viewModel;

    public HabitDetailsPage(HabitDetailsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }
}
