using DG.Tweening;
using UnityEngine;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new UnitJumpAnimationData", menuName = "StaticData/UnitJumpAnimationData")]
    public class UnitJumpAnimationData : ScriptableObject
    {
        public float JumpPower => _jumpPower;
        public float Time => _time;
        public Ease Ease => _ease;

        [SerializeField] private float _jumpPower;
        [SerializeField] private float _time;
        [SerializeField] private Ease _ease;
    }
}