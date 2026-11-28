using SuperFantasyKingdom.UI;
using UnityEngine;

namespace VisitorCalendar
{
    public static class CalendarPageApi
    {
        /// <summary>Refreshes appointment icons and actions for the 28 dates displayed by One More Dawn.</summary>
        public static void SetPage(UICalendar calendar, int firstDay, GameObject controls)
        {
            if (calendar && firstDay >= 1 && calendar.TryGetComponent<CalendarView>(out var view))
                view.SetPage(firstDay, controls);
        }
    }
}
