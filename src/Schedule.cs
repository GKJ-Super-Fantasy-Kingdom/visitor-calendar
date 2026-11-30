using System;
using System.Collections.Generic;
using SuperFantasyKingdom;

namespace VisitorCalendar
{
    // One snapshot per calendar opening. Both the calendar and HUD use these rules.
    internal sealed class Schedule
    {
        internal readonly Dictionary<Actors, int> FixedDays = new Dictionary<Actors, int>();
        internal readonly int[] Invitations = new int[4];
        internal readonly HashSet<Actors> Known = new HashSet<Actors>();
        internal readonly HashSet<Actors> Arrived = new HashSet<Actors>();
        internal readonly HashSet<Actors> ArrivalOnly = new HashSet<Actors>();
        internal VisitHistory History = new VisitHistory();
        internal bool SharedArrivalOverride;
        internal bool CaravanGateOpened = true;
        internal bool AllowBeforeGiantGate;
        internal int ConsumedCaravanDay;
        internal bool PendingMerchantCharter;
        internal bool VanillaCaravanUnlock = true;
        internal int Today, LastDay, HermitInterval, HermitFirstReturn, CaravanStart;
        internal int CaravanInterval = 1;
        internal bool CaravansUnlocked, Challenge;
        internal bool HermitOfferPossible = true;

        internal List<Actors> ForDay(int day)
        {
            var result = new List<Actors>();
            if (day < 1 || day > LastDay) return result;
            if (History.Days.TryGetValue(day, out var visits))
                foreach (var actor in visits.Keys) Add(actor, observed: true);
            if (day < Today) return result;
            foreach (var entry in FixedDays)
                if (entry.Value == day) Add(entry.Key);

            if (day <= 28 && day % 7 == 0)
            {
                var guest = (Actors)Invitations[day / 7 - 1];
                // The Wizard invitation is stored with the alternate actor ID.
                Add(guest == Actors.WizardUnknown ? Actors.Wizard : guest);
            }

            int firstHermit = HermitFirstReturn > 2 ? HermitFirstReturn : 2 + HermitInterval;
            if (!Challenge && HermitInterval > 0 && day >= firstHermit && (day - firstHermit) % HermitInterval == 0 &&
                (day != Today || HermitOfferPossible))
                Add(Actors.Hermit);
            if (!Challenge && CaravanStart > 0 && CaravanInterval > 0 && day >= CaravanStart &&
                (day - CaravanStart) % CaravanInterval == 0 &&
                (VanillaCaravanUnlock ? CaravansUnlocked || day > 14 : day == Today && CaravansUnlocked))
                Add(Actors.Caravan, beforeGate: AllowBeforeGiantGate);
            if (day == Today)
                foreach (var actor in Arrived) Add(actor, observed: true);
            return result;

            void Add(Actors actor, bool observed = false, bool beforeGate = false)
            {
                if (!observed && (SharedArrivalOverride || ArrivalOnly.Contains(actor) ||
                    (actor == Actors.Caravan && ((!CaravanGateOpened && !beforeGate) || day == ConsumedCaravanDay || CanStillMove(day))))) return;
                if ((Known.Contains(actor) || beforeGate) && !result.Contains(actor)) result.Add(actor);
            }
        }

        internal bool HasVisit(int day, Actors actor, out bool claimed)
        {
            claimed = false;
            return (History.Days.TryGetValue(day, out var visits) && visits.TryGetValue(actor, out claimed)) ||
                (day == Today && Arrived.Contains(actor));
        }

        internal string Status(int day, Actors actor, bool claimedToday)
        {
            bool visited = HasVisit(day, actor, out bool claimed);
            if (day == Today && claimedToday) return "Claimed Today";
            if (day < Today && visited && claimed) return "Visited · Claimed";
            if (visited) return "Visited";
            return "Forecast";
        }

        internal int? NextCaravan()
        {
            if (Today >= LastDay)
                return null;

            int? next = null;
            if (FixedDays.TryGetValue(Actors.Caravan, out int fixedDay))
                Consider(fixedDay);
            for (int i = 0; i < Invitations.Length; i++)
                if (Invitations[i] == (int)Actors.Caravan)
                    Consider((i + 1) * 7);
            foreach (var day in History.Days)
                if (day.Key > Today && day.Value.ContainsKey(Actors.Caravan))
                    Consider(day.Key);

            if (!Challenge && CaravanStart > 0 && CaravanInterval > 0 && VanillaCaravanUnlock &&
                !SharedArrivalOverride && !ArrivalOnly.Contains(Actors.Caravan))
            {
                long day = Math.Max(Math.Max((long)Today + 1, CaravanStart), CaravansUnlocked ? 1 : 15);
                day += (CaravanInterval - (day - CaravanStart) % CaravanInterval) % CaravanInterval;
                // A native booking can move once. The caravan already consumed by a
                // Merchant charter is the only other single-date exclusion.
                while (day <= LastDay && (day == ConsumedCaravanDay || CanStillMove((int)day)))
                    day += CaravanInterval;
                if (day <= LastDay)
                    Consider((int)day);
            }
            return next;

            void Consider(int day)
            {
                if (day > Today && day <= LastDay && (!next.HasValue || day < next.Value) &&
                    ForDay(day).Contains(Actors.Caravan))
                    next = day;
            }
        }

        internal static string CellMarker(bool hasPortrait, int index, int count, int slots = 3)
        {
            if (count > slots && index == slots - 1) return "+" + (count - index);
            return hasPortrait ? null : "•";
        }

        private bool CanStillMove(int day)
        {
            if (!PendingMerchantCharter || day <= (long)Today + 1) return false;
            // Only the first remaining appointment can move. Once its early day
            // has loaded with the guest slot busy, tomorrow keeps its booking.
            FixedDays.TryGetValue(Actors.Caravan, out int first);
            if (first < Today) first = int.MaxValue;
            for (int i = 0; i < Invitations.Length; i++)
            {
                int booked = (i + 1) * 7;
                if (booked >= Today && Invitations[i] == (int)Actors.Caravan)
                    first = Math.Min(first, booked);
            }
            return day == first;
        }
    }
}
