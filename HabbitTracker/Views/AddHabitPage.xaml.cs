using HabbitTracker.ViewModels;

namespace HabbitTracker.Views;

public partial class AddHabitPage : ContentPage
{
    private readonly AddHabitViewModel _viewModel;

    public AddHabitPage(AddHabitViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCategoriesCommand.ExecuteAsync(null);
    }
}
