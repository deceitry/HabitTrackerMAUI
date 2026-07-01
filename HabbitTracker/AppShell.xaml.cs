using HabbitTracker.Views;

namespace HabbitTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AddHabitPage), typeof(AddHabitPage));
            Routing.RegisterRoute(nameof(EditHabitPage), typeof(EditHabitPage));
            Routing.RegisterRoute(nameof(HabitDetailsPage), typeof(HabitDetailsPage));
            Routing.RegisterRoute(nameof(CategoryPage), typeof(CategoryPage));
        }
    }
}
