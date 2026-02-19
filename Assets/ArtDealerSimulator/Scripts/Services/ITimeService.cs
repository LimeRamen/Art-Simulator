using ArtDealerSimulator.Domain;

namespace ArtDealerSimulator.Services
{
    /// <summary>
    /// Contract for deterministic date progression.
    /// </summary>
    public interface ITimeService
    {
        GameDate CurrentDate { get; }
        void SetDate(GameDate date);
        void AdvanceOneDay();
        void AdvanceDays(int days);
    }
}
