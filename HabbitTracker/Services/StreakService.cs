using HabbitTracker.Models;

namespace HabbitTracker.Services;

// Статический сервис для расчёта серий (стриков) выполнения привычек
public static class StreakService
{
    // Считает общую серию: сколько дней подряд пользователь выполнял ВСЕ привычки,
    // которые существовали в тот день (созданы до и не заархивированы)
    public static int CalculateOverallCurrentStreak(
        IList<Habit> allHabits,
        IList<HabitCompletion> allCompletions)
    {
        var today = DateTime.UtcNow.Date;

        // Группируем выполнения по дате: дата → множество Id выполненных привычек
        var completionsByDate = allCompletions
            .GroupBy(c => c.CompletedDate.Date)
            .ToDictionary(g => g.Key, g => g.Select(c => c.HabitId).ToHashSet());

        // Локальная функция: был ли день полностью выполнен?
        bool IsDayComplete(DateTime day)
        {
            // Берём только привычки, которые существовали в этот день
            var habitsOnDay = allHabits
                .Where(h => h.CreatedAt.Date <= day &&
                            (h.ArchivedAt == null || h.ArchivedAt.Value.Date > day))
                .ToList();

            // Если привычек не было — день не считается выполненным
            if (habitsOnDay.Count == 0)
                return false;

            // Если нет ни одного выполнения за этот день — не выполнен
            if (!completionsByDate.TryGetValue(day, out var completedIds))
                return false;

            // Все привычки должны быть выполнены
            return habitsOnDay.All(h => completedIds.Contains(h.Id));
        }

        // Если сегодня ещё не все выполнены — начинаем проверку со вчера (день ещё идёт)
        var startDay = IsDayComplete(today) ? today : today.AddDays(-1);

        if (!IsDayComplete(startDay))
            return 0;

        // Идём назад по дням пока серия не прервётся
        int streak = 0;
        var day = startDay;
        while (IsDayComplete(day))
        {
            streak++;
            day = day.AddDays(-1);
        }

        return streak;
    }

    // Считает текущую серию для одной привычки по списку дат выполнений
    // Серия считается активной, если последнее выполнение было сегодня или вчера
    public static int CalculateCurrentStreak(IEnumerable<DateTime> completionDates)
    {
        // Убираем дубликаты и сортируем от новых к старым
        var dates = completionDates
            .Select(d => d.Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        if (dates.Count == 0)
            return 0;

        var today = DateTime.UtcNow.Date;
        var yesterday = today.AddDays(-1);

        // Если последнее выполнение было раньше вчера — серия прервана
        if (dates[0] < yesterday)
            return 0;

        // Считаем последовательные дни подряд
        int streak = 1;
        for (int i = 1; i < dates.Count; i++)
        {
            if (dates[i] == dates[i - 1].AddDays(-1))
                streak++;
            else
                break;
        }

        return streak;
    }

    // Считает лучшую серию за всё время для одной привычки
    public static int CalculateBestStreak(IEnumerable<DateTime> completionDates)
    {
        // Убираем дубликаты и сортируем от старых к новым
        var dates = completionDates
            .Select(d => d.Date)
            .Distinct()
            .OrderBy(d => d)
            .ToList();

        if (dates.Count == 0)
            return 0;

        int best = 1, current = 1;
        for (int i = 1; i < dates.Count; i++)
        {
            if (dates[i] == dates[i - 1].AddDays(1))
            {
                // Дни идут подряд — увеличиваем текущую серию
                current++;
                if (current > best)
                    best = current;
            }
            else
            {
                // Серия прервалась — сбрасываем счётчик
                current = 1;
            }
        }

        return best;
    }
}
