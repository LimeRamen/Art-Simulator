using System;
using System.IO;
using ArtDealerSimulator.Domain;
using UnityEngine;

namespace ArtDealerSimulator.Persistence
{
    /// <summary>
    /// JSON persistence implementation writing one save file under persistentDataPath.
    /// TODO: Add versioning/migration support when save schema evolves.
    /// </summary>
    public class JsonSaveService : ISaveService
    {
        private const string SaveFileName = "save.json";
        private readonly string _savePath;

        [Serializable]
        private class SaveData
        {
            public int year;
            public int month;
            public int day;
            public long money;
            public int publicReputation;
            public int artWorldReputation;
            public int commercialReputation;
        }

        public JsonSaveService()
        {
            _savePath = Path.Combine(Application.persistentDataPath, SaveFileName);
        }

        public bool HasSave()
        {
            return File.Exists(_savePath);
        }

        public void Save(GameState state)
        {
            SaveData data = new SaveData
            {
                year = state.CurrentDate.Year,
                month = state.CurrentDate.Month,
                day = state.CurrentDate.Day,
                money = state.Money,
                publicReputation = state.PublicReputation,
                artWorldReputation = state.ArtWorldReputation,
                commercialReputation = state.CommercialReputation
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(_savePath, json);
        }

        public GameState Load()
        {
            if (!HasSave())
            {
                throw new FileNotFoundException("Save file was not found.", _savePath);
            }

            string json = File.ReadAllText(_savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null)
            {
                throw new InvalidDataException("Save file is empty or invalid JSON.");
            }

            GameDate date = new GameDate(data.year, data.month, data.day);
            return new GameState(date, data.money, data.publicReputation, data.artWorldReputation, data.commercialReputation);
        }
    }
}
