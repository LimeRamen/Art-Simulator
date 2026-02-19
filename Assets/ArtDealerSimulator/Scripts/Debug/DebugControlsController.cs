using ArtDealerSimulator.Core;
using ArtDealerSimulator.Domain;
using ArtDealerSimulator.Persistence;
using ArtDealerSimulator.Services;
using UnityEngine;

namespace ArtDealerSimulator.Debugging
{
    /// <summary>
    /// Temporary debug controls for exercising core services.
    /// </summary>
    public class DebugControlsController : MonoBehaviour
    {
        private ITimeService _timeService;
        private IGameStateService _gameStateService;
        private ISaveService _saveService;

        private void Awake()
        {
            _timeService = ServiceLocator.Get<ITimeService>();
            _gameStateService = ServiceLocator.Get<IGameStateService>();
            _saveService = ServiceLocator.Get<ISaveService>();
        }

        private void OnGUI()
        {
            const int width = 200;
            const int height = 36;
            const int spacing = 8;
            int y = 12;

            if (GUI.Button(new Rect(12, y, width, height), "Advance 1 Day"))
            {
                AdvanceDays(1);
            }

            y += height + spacing;
            if (GUI.Button(new Rect(12, y, width, height), "Advance 30 Days"))
            {
                AdvanceDays(30);
            }

            y += height + spacing;
            if (GUI.Button(new Rect(12, y, width, height), "Save Game"))
            {
                _saveService.Save(_gameStateService.State);
                Debug.Log("Game saved.");
            }

            y += height + spacing;
            if (GUI.Button(new Rect(12, y, width, height), "Load Game"))
            {
                LoadGame();
            }

            y += height + spacing;
            if (GUI.Button(new Rect(12, y, width, height), "Print Current State"))
            {
                PrintState();
            }
        }

        private void AdvanceDays(int days)
        {
            _timeService.AdvanceDays(days);
            _gameStateService.SetDate(_timeService.CurrentDate);
            Debug.Log($"Advanced time by {days} day(s). Date: {_timeService.CurrentDate}");
        }

        private void LoadGame()
        {
            if (!_saveService.HasSave())
            {
                Debug.LogWarning("No save file found.");
                return;
            }

            GameState loadedState = _saveService.Load();
            _gameStateService.SetDate(loadedState.CurrentDate);
            _gameStateService.SetMoney(loadedState.Money);
            _gameStateService.SetPublicReputation(loadedState.PublicReputation);
            _gameStateService.SetArtWorldReputation(loadedState.ArtWorldReputation);
            _gameStateService.SetCommercialReputation(loadedState.CommercialReputation);
            _timeService.SetDate(loadedState.CurrentDate);

            Debug.Log("Game loaded.");
            PrintState();
        }

        private void PrintState()
        {
            GameState state = _gameStateService.State;
            Debug.Log(
                $"Date={state.CurrentDate}, " +
                $"Money={state.Money}, " +
                $"PublicRep={state.PublicReputation}, " +
                $"ArtWorldRep={state.ArtWorldReputation}, " +
                $"CommercialRep={state.CommercialReputation}");
        }
    }
}
