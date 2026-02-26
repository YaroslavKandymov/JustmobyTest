using Cysharp.Threading.Tasks;
using DG.Tweening;
using Project.StaticData;
using UnityEngine;

namespace Project.Game
{
    public class UnitJumpAnimator
    {
        private readonly UnitJumpAnimationData _data;

        public UnitJumpAnimator(UnitJumpAnimationData data)
        {
            _data = data;
        }

        public async UniTask Jump(Transform transform, Vector3 targetPosition)
        {
            await transform.DOJump(targetPosition, _data.JumpPower, 1, _data.Time).SetEase(_data.Ease);
        }
    }
}