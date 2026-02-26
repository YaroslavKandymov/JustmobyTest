using System.Collections.Generic;
using System.Linq;
using Project.Interfaces;
using Project.StaticData;
using UnityEngine;

namespace Project.Services
{
    public class GameDataConfigProvider : IGameDataProvider
    {
        private readonly GameConfig _gameConfig;

        public GameDataConfigProvider(GameConfig gameConfig)
        {
            _gameConfig = gameConfig;
        }

        public IEnumerable<Sprite> GetSprites()
        {
            return _gameConfig.CubesList;
        }

        public Sprite GetSpriteByName(string spriteName)
        {
            return _gameConfig.CubesList.FirstOrDefault(s => s.name == spriteName);
        }
    }
}