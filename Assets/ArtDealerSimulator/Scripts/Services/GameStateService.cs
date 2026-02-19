using ArtDealerSimulator.Domain;

namespace ArtDealerSimulator.Services
{
    /// <summary>
    /// Central state container service.
    /// TODO: Add validation and event publishing when systems are connected.
    /// </summary>
    public class GameStateService : IGameStateService
    {
        public GameState State { get; private set; }

        public GameStateService(GameState initialState)
        {
            State = initialState;
        }

        public void SetDate(GameDate date)
        {
            State.CurrentDate = date;
        }

        public void SetMoney(long money)
        {
            State.Money = money;
        }

        public void SetPublicReputation(int value)
        {
            State.PublicReputation = value;
        }

        public void SetArtWorldReputation(int value)
        {
            State.ArtWorldReputation = value;
        }

        public void SetCommercialReputation(int value)
        {
            State.CommercialReputation = value;
        }
    }
}
