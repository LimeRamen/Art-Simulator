using System;

namespace ArtDealerSimulator.Domain
{
    /// <summary>
    /// Canonical domain state for the simulation.
    /// TODO: Expand with inventory, contracts, and progression systems.
    /// </summary>
    [Serializable]
    public class GameState
    {
        public GameDate CurrentDate;
        public long Money;
        public int PublicReputation;
        public int ArtWorldReputation;
        public int CommercialReputation;

        public GameState(GameDate currentDate, long money, int publicReputation, int artWorldReputation, int commercialReputation)
        {
            CurrentDate = currentDate;
            Money = money;
            PublicReputation = publicReputation;
            ArtWorldReputation = artWorldReputation;
            CommercialReputation = commercialReputation;
        }

        public static GameState CreateDefault()
        {
            return new GameState(new GameDate(2025, 1, 1), 0L, 0, 0, 0);
        }
    }
}
