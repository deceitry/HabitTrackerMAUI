using HabbitTracker.Repositories;
using HabbitTracker.Services;
using HabbitTracker.ViewModels;
using HabbitTracker.Views;
using Microsoft.Extensions.Logging;

namespace HabbitTracker
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<DatabaseService>();

            builder.Services.AddSingleton<IHabitRepository, HabitRepository>();
            builder.Services.AddSingleton<IHabitCompletionRepository, HabitCompletionRepository>();
            builder.Services.AddSingleton<ICategoryRepository, CategoryRepository>();

            builder.Services.AddTransient<HabitsListViewModel>();
            builder.Services.AddTransient<AddHabitViewModel>();
            builder.Services.AddTransient<EditHabitViewModel>();
            builder.Services.AddTransient<StatsPageViewModel>();
            builder.Services.AddTransient<HabitDetailsViewModel>();
            builder.Services.AddTransient<CategoryViewModel>();

            builder.Services.AddTransient<HabitsPage>();
            builder.Services.AddTransient<AddHabitPage>();
            builder.Services.AddTransient<EditHabitPage>();
            builder.Services.AddTransient<StatsPage>();
            builder.Services.AddTransient<HabitDetailsPage>();
            builder.Services.AddTransient<CategoryPage>();

            return builder.Build();
        }
    }
}
