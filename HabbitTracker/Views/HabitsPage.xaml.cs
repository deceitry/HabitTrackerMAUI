using HabbitTracker.ViewModels;

namespace HabbitTracker.Views;

public partial class HabitsPage : ContentPage
{
    private readonly HabitsListViewModel _viewModel;

    public HabitsPage(HabitsListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadHabitsCommand.ExecuteAsync(null);
    }

    private async void OnFabClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        await Task.WhenAll(btn.ScaleToAsync(0.85, 80), btn.FadeToAsync(0.7, 80));
        await Task.WhenAll(btn.ScaleToAsync(1.0, 80), btn.FadeToAsync(1.0, 80));
        await Shell.Current.GoToAsync(nameof(AddHabitPage));
    }

    private async void OnConfirmClicked(object sender, EventArgs e)
    {
        var btn = (ImageButton)sender;
        await Task.WhenAll(btn.ScaleToAsync(1.3, 90), btn.FadeToAsync(0.5, 90));
        await Task.WhenAll(btn.ScaleToAsync(0.0, 90), btn.FadeToAsync(0.0, 90));
    }
}
