using Project.Enums;
using UnityEngine;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new CubeData", menuName = "StaticData/CubeData")]
    public class CubeData : ScriptableObject
    {
        public Color ColorType => _colorType;
        public Sprite Sprite => _sprite;

        [SerializeField] private Color _colorType;
        [SerializeField] private Sprite _sprite;
    }
}