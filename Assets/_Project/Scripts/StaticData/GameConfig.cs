using System.Collections.Generic;
using UnityEngine;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new GameConfig", menuName = "StaticData/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        public IReadOnlyCollection<Sprite> CubesList => _cubesList;

        [SerializeField] private Sprite[] _cubesList;
    }
}