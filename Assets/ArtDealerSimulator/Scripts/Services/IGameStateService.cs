using ArtDealerSimulator.Domain;

namespace ArtDealerSimulator.Services
{
    /// <summary>
    /// Access layer for mutable game state values.
    /// </summary>
    public interface IGameStateService
    {
        GameState State { get; }

        void SetDate(GameDate date);
        void SetMoney(long money);
        void SetPublicReputation(int value);
        void SetArtWorldReputation(int value);
        void SetCommercialReputation(int value);
    }
}
