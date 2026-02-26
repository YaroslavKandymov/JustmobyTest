using System.Collections.Generic;
using UnityEngine;

namespace Project.Interfaces
{
    public interface IGameDataProvider
    {
        public IEnumerable<Sprite> GetSprites();
        public Sprite GetSpriteByName(string spriteName);
    }
}