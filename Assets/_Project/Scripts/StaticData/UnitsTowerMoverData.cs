using DG.Tweening;
using UnityEngine;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new UnitsTowerMoverData", menuName = "StaticData/UnitsTowerMoverData")]
    public class UnitsTowerMoverData : ScriptableObject
    {
        public float MoveTime => _moveTime;
        public Ease MoveEase => _moveEase;

        [SerializeField] private float _moveTime;
        [SerializeField] private Ease _moveEase;
    }
}