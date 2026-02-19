using System;

namespace ArtDealerSimulator.Domain
{
    /// <summary>
    /// Immutable value object representing the in-game calendar date.
    /// Uses UTC DateTime internally for deterministic day-based progression.
    /// </summary>
    [Serializable]
    public struct GameDate : IEquatable<GameDate>
    {
        public int Year;
        public int Month;
        public int Day;

        public GameDate(int year, int month, int day)
        {
            // DateTime constructor validates values and throws for invalid dates.
            DateTime validated = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
            Year = validated.Year;
            Month = validated.Month;
            Day = validated.Day;
        }

        public GameDate AddDays(int days)
        {
            DateTime dateTime = ToDateTime().AddDays(days);
            return FromDateTime(dateTime);
        }

        public DateTime ToDateTime()
        {
            return new DateTime(Year, Month, Day, 0, 0, 0, DateTimeKind.Utc);
        }

        public static GameDate FromDateTime(DateTime dateTime)
        {
            DateTime normalized = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
            return new GameDate(normalized.Year, normalized.Month, normalized.Day);
        }

        public bool Equals(GameDate other)
        {
            return Year == other.Year && Month == other.Month && Day == other.Day;
        }

        public override bool Equals(object obj)
        {
            return obj is GameDate other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = (hash * 31) + Year;
                hash = (hash * 31) + Month;
                hash = (hash * 31) + Day;
                return hash;
            }
        }

        public override string ToString()
        {
            return $"{Year:D4}-{Month:D2}-{Day:D2}";
        }
    }
}
