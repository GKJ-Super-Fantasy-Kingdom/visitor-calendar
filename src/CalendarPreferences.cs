using System.Collections.Generic;
using BepInEx.Configuration;
using SuperFantasyKingdom;

namespace VisitorCalendar
{
    internal enum ForecastRange
    {
        AllKnownDates, TodayOnly, Next3Days, Next7Days, Next14Days, Off
    }

    internal enum BadgeDensity
    {
        Full, Compact, ButtonOnly, Hidden
    }

    internal sealed class CalendarPreferences
    {
        internal ForecastRange Forecasts = ForecastRange.AllKnownDates;
        internal BadgeDensity Badge = BadgeDensity.Full;
        internal bool ShowHermit = true, ShowMerchant = true, ShowCaravan = true, ShowOtherVisitors = true;
        internal bool ShowContractDeadlines = true, ShowPrepaidCommissions = true;

        internal static CalendarPreferences Load(ConfigFile config)
        {
            var options = new CalendarPreferences();
            options.Forecasts = config.Bind("Calendar", "ForecastRange", options.Forecasts,
                "Days ahead to show visitor forecasts, measured from the current game day. Observed visits and delivery reminders have their own visibility rules.").Value;
            options.Badge = config.Bind("HUD", "BadgeDensity", options.Badge,
                "Full shows today's visible visitors and their statuses, Compact shows a count, ButtonOnly shows a launcher, and Hidden uses the native calendar controls.").Value;
            options.ShowHermit = config.Bind("Visitors", "ShowHermit", options.ShowHermit,
                "Show Hermit forecasts and visits in the calendar and HUD badge.").Value;
            options.ShowMerchant = config.Bind("Visitors", "ShowMerchant", options.ShowMerchant,
                "Show Merchant forecasts and visits in the calendar and HUD badge.").Value;
            options.ShowCaravan = config.Bind("Visitors", "ShowCaravan", options.ShowCaravan,
                "Show Caravan forecasts and visits in the calendar and HUD badge.").Value;
            options.ShowOtherVisitors = config.Bind("Visitors", "ShowOtherVisitors", options.ShowOtherVisitors,
                "Show other discovered or observed guests in the calendar and HUD badge.").Value;
            options.ShowContractDeadlines = config.Bind("Reminders", "ShowContractDeadlines", options.ShowContractDeadlines,
                "Show deadlines for accepted contracts when Weekly Contracts is installed.").Value;
            options.ShowPrepaidCommissions = config.Bind("Reminders", "ShowPrepaidCommissions", options.ShowPrepaidCommissions,
                "Show prepaid commission deliveries and forecasts, including an undated Next Caravan reminder, when Caravan Commissions is installed.").Value;
            return options;
        }

        internal bool FiltersAppointments => Forecasts != ForecastRange.AllKnownDates ||
            !ShowHermit || !ShowMerchant || !ShowCaravan || !ShowOtherVisitors ||
            !ShowContractDeadlines || !ShowPrepaidCommissions;

        internal List<Actors> VisibleVisitors(Schedule schedule, int day)
        {
            var visitors = schedule.ForDay(day);
            long daysAhead = (long)day - schedule.Today;
            bool showForecast = Forecasts switch
            {
                ForecastRange.Off => false,
                ForecastRange.TodayOnly => daysAhead == 0,
                ForecastRange.Next3Days => daysAhead <= 3,
                ForecastRange.Next7Days => daysAhead <= 7,
                ForecastRange.Next14Days => daysAhead <= 14,
                _ => true
            };
            visitors.RemoveAll(actor => !ShowsVisitor(actor) ||
                (!showForecast && !schedule.HasVisit(day, actor, out _)));
            return visitors;
        }

        private bool ShowsVisitor(Actors actor) => actor switch
        {
            Actors.Hermit => ShowHermit,
            Actors.Merchant => ShowMerchant,
            Actors.Caravan => ShowCaravan,
            _ => ShowOtherVisitors
        };
    }
}
