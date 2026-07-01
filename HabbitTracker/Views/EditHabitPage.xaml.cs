using HabbitTracker.ViewModels;

namespace HabbitTracker.Views;

public partial class EditHabitPage : ContentPage
{
    public EditHabitPage(EditHabitViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
