using UnityEngine;
using UnityEngine.Localization;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new GameScreenData", menuName = "StaticData/GameScreenData")]
    public class GameScreenData : ScriptableObject
    {
        public LocalizedString CubeStayed => _cubeStayed;
        public LocalizedString CubeDisappeared => _cubeDisappeared;
        public LocalizedString ScreenBoundary => _screenBoundary;
        public LocalizedString CubeThrown => _cubeThrown;
        public float TextShowTime => _textShowTime;
        public float TextExistTime => _textExistTime;
        
        [SerializeField] private LocalizedString _cubeStayed;
        [SerializeField] private LocalizedString _cubeDisappeared;
        [SerializeField] private LocalizedString _screenBoundary;
        [SerializeField] private LocalizedString _cubeThrown;
        [SerializeField] private float _textShowTime;
        [SerializeField] private float _textExistTime;
    }
}