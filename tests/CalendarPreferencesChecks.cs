using System;
using System.IO;
using System.Linq;
using BepInEx.Configuration;
using SuperFantasyKingdom;
using VisitorCalendar;

internal static class CalendarPreferencesChecks
{
    internal static void Run()
    {
        var configPath = Path.GetTempFileName();
        try
        {
            var options = CalendarPreferences.Load(new ConfigFile(configPath, true));
            if (options.Forecasts != ForecastRange.AllKnownDates || options.Badge != BadgeDensity.Full ||
                options.FiltersAppointments)
                throw new Exception("Generated config changed the original calendar defaults");

            File.WriteAllText(configPath, "[Calendar]\nForecastRange = Off\n[HUD]\nBadgeDensity = Compact\n" +
                "[Visitors]\nShowCaravan = false\n[Reminders]\nShowContractDeadlines = false\n");
            options = CalendarPreferences.Load(new ConfigFile(configPath, false));
            if (options.Forecasts != ForecastRange.Off || options.Badge != BadgeDensity.Compact ||
                options.ShowCaravan || options.ShowContractDeadlines || !options.ShowPrepaidCommissions ||
                !options.ShowHermit || !options.ShowMerchant || !options.ShowOtherVisitors)
                throw new Exception("Config overrides failed or changed a missing setting's default");
        }
        finally { File.Delete(configPath); }

        var extraGuest = (Actors)7001;
        var schedule = new Schedule { Today = 31, LastDay = 60, CaravanStart = 31, CaravansUnlocked = true };
        schedule.Known.UnionWith(new[] { Actors.Hermit, Actors.Merchant, Actors.Caravan, extraGuest });
        schedule.FixedDays[Actors.Hermit] = 31;
        schedule.Arrived.UnionWith(new[] { Actors.Merchant, extraGuest });
        schedule.History.Record(29, Actors.Hermit, true);
        var view = new CalendarPreferences();

        foreach (int day in new[] { 29, 31, 32, 60 })
            if (!view.VisibleVisitors(schedule, day).SequenceEqual(schedule.ForDay(day)))
                throw new Exception($"Display defaults changed visitors or order on day {day}");

        foreach (var (range, horizon) in new[]
        {
            (ForecastRange.TodayOnly, 0), (ForecastRange.Next3Days, 3),
            (ForecastRange.Next7Days, 7), (ForecastRange.Next14Days, 14)
        })
        {
            view.Forecasts = range;
            if (!view.VisibleVisitors(schedule, schedule.Today + horizon).Contains(Actors.Caravan) ||
                view.VisibleVisitors(schedule, schedule.Today + horizon + 1).Contains(Actors.Caravan))
                throw new Exception($"Wrong forecast boundary for {range} on extended calendar dates");
        }

        view.Forecasts = ForecastRange.Off;
        if (!view.VisibleVisitors(schedule, 31).SequenceEqual(new[] { Actors.Merchant, extraGuest }) ||
            !view.VisibleVisitors(schedule, 29).SequenceEqual(new[] { Actors.Hermit }) ||
            schedule.Status(29, Actors.Hermit, false) != "Visited · Claimed")
            throw new Exception("Hiding forecasts removed an observed arrival or claim");

        view.Forecasts = ForecastRange.AllKnownDates;
        view.ShowHermit = view.ShowMerchant = view.ShowCaravan = view.ShowOtherVisitors = false;
        if (view.VisibleVisitors(schedule, 29).Count != 0 || view.VisibleVisitors(schedule, 31).Count != 0)
            throw new Exception("Category filters left a hidden visitor visible");
        foreach (var only in new[]
        {
            (new CalendarPreferences { ShowMerchant = false, ShowCaravan = false, ShowOtherVisitors = false }, Actors.Hermit),
            (new CalendarPreferences { ShowHermit = false, ShowCaravan = false, ShowOtherVisitors = false }, Actors.Merchant),
            (new CalendarPreferences { ShowHermit = false, ShowMerchant = false, ShowOtherVisitors = false }, Actors.Caravan),
            (new CalendarPreferences { ShowHermit = false, ShowMerchant = false, ShowCaravan = false }, extraGuest)
        })
            if (!only.Item1.VisibleVisitors(schedule, 31).SequenceEqual(new[] { only.Item2 }))
                throw new Exception($"Category filter affected another visitor when showing {only.Item2}");

        view.Forecasts = ForecastRange.Off;
        bool Deadline(out string title, out int quantity, out string resource, out int day)
        {
            title = "Bread Order";
            quantity = 6;
            resource = "Bread";
            day = 49;
            return true;
        }
        bool Commission(out int day) { day = -1; return true; }
        var notices = CalendarNotice.Read(schedule, Deadline, Commission, e => throw e, view);
        if (notices.Count != 2 || notices[0].Day != 49 || notices[1].Day != 32 || schedule.NextCaravan() != 32)
            throw new Exception("Calendar display filters changed a commitment or caravan schedule");
        view.ShowContractDeadlines = false;
        if (!CalendarNotice.Read(schedule, Deadline, Commission, e => throw e, view).Single().IsCommission)
            throw new Exception("Hiding deadlines affected a prepaid commission");
        view.ShowContractDeadlines = true;
        view.ShowPrepaidCommissions = false;
        if (CalendarNotice.Read(schedule, Deadline, Commission, e => throw e, view).Single().IsCommission)
            throw new Exception("Hiding commissions affected a contract deadline");
        view.ShowContractDeadlines = false;
        if (CalendarNotice.Read(schedule, Deadline, Commission, e => throw e, view).Count != 0)
            throw new Exception("Disabled reminder types remained visible");
        view.ShowPrepaidCommissions = true;
        schedule.LastDay = schedule.Today;
        var undated = CalendarNotice.Read(schedule, Deadline, Commission, e => throw e, view).Single();
        if (undated.Title != "Next Caravan" || undated.Day.HasValue)
            throw new Exception("An undated prepaid commission was hidden by the forecast filter");

        Console.WriteLine("Config defaults, overrides, forecast boundaries, visitor filters and independent reminders passed.");
    }
}
