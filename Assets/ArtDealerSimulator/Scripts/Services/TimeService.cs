using System;
using ArtDealerSimulator.Domain;

namespace ArtDealerSimulator.Services
{
    /// <summary>
    /// Day-based deterministic time service independent from frame updates.
    /// </summary>
    public class TimeService : ITimeService
    {
        public GameDate CurrentDate { get; private set; }

        public TimeService(GameDate startDate)
        {
            CurrentDate = startDate;
        }

        public void SetDate(GameDate date)
        {
            CurrentDate = date;
        }

        public void AdvanceOneDay()
        {
            AdvanceDays(1);
        }

        public void AdvanceDays(int days)
        {
            if (days < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(days), "Cannot advance a negative number of days.");
            }

            CurrentDate = CurrentDate.AddDays(days);
        }
    }
}
