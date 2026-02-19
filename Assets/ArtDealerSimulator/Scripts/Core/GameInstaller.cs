using ArtDealerSimulator.Domain;
using ArtDealerSimulator.Persistence;
using ArtDealerSimulator.Services;
using UnityEngine;

namespace ArtDealerSimulator.Core
{
    /// <summary>
    /// Initializes and wires base services one time at runtime.
    /// Attach this to a bootstrap scene object.
    /// </summary>
    public class GameInstaller : MonoBehaviour
    {
        [SerializeField] private bool dontDestroyOnLoad = true;

        private static bool _isInitialized;

        private void Awake()
        {
            if (_isInitialized)
            {
                Destroy(gameObject);
                return;
            }

            InitializeServices();

            if (dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }

            _isInitialized = true;
        }

        private void InitializeServices()
        {
            GameState defaultState = GameState.CreateDefault();

            ITimeService timeService = new TimeService(defaultState.CurrentDate);
            IGameStateService gameStateService = new GameStateService(defaultState);
            ISaveService saveService = new JsonSaveService();

            ServiceLocator.Register(timeService);
            ServiceLocator.Register(gameStateService);
            ServiceLocator.Register(saveService);

            // TODO: Register future economy, artist, and market services here.
        }
    }
}
