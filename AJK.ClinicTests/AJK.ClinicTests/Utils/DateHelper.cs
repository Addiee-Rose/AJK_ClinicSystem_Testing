namespace AJK.ClinicTests.Utils;

public static class DateHelper
{
    private static readonly Random _random = new Random();

    // extraWeeks = 0 gives the next one, 1 gives the one after that
    public static DateTime NextDay(DayOfWeek day, int extraWeeks = 0)
    {
        DateTime date = DateTime.Today.AddDays(1);

        while (date.DayOfWeek != day)
        {
            date = date.AddDays(1);
        }

        return date.AddDays(7 * extraWeeks);
    }

    public static DateTime NextMonday(int extraWeeks = 0)
    {
        return NextDay(DayOfWeek.Monday, extraWeeks);
    }

    // A Monday somewhere in the next 3 to 40 weeks. Used when a test APPROVES an appointment,
    // so repeated test runs do not collide with approvals left from earlier runs.
    public static DateTime RandomMonday()
    {
        return NextMonday(_random.Next(3, 40));
    }

    // A random time between 09:00 and 10:59, such as "09:47"
    public static string RandomTime()
    {
        int minutes = _random.Next(540, 660);
        return TimeSpan.FromMinutes(minutes).ToString(@"hh\:mm");
    }

    // AddMinutes("09:30", 30) gives "10:00"
    public static string AddMinutes(string time, int minutes)
    {
        return TimeSpan.Parse(time).Add(TimeSpan.FromMinutes(minutes)).ToString(@"hh\:mm");
    }

    public static string Format(DateTime date)
    {
        return date.ToString("yyyy-MM-dd");
    }

    public static string Today => Format(DateTime.Today);
    public static string Tomorrow => Format(DateTime.Today.AddDays(1));
    public static string Yesterday => Format(DateTime.Today.AddDays(-1));
}
