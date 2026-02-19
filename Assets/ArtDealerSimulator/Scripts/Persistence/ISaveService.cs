using ArtDealerSimulator.Domain;

namespace ArtDealerSimulator.Persistence
{
    /// <summary>
    /// Contract for persisting and restoring plain game state data.
    /// </summary>
    public interface ISaveService
    {
        bool HasSave();
        void Save(GameState state);
        GameState Load();
    }
}
