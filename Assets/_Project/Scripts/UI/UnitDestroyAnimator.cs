using Cysharp.Threading.Tasks;
using DG.Tweening;
using Project.StaticData;
using Project.UI.Views;

namespace Project.UI
{
    public class UnitDestroyAnimator
    {
        private readonly UnitDestroyAnimatorData _data;

        public UnitDestroyAnimator(UnitDestroyAnimatorData data)
        {
            _data = data;
        }

        public async UniTask Destroy(UIUnitView view)
        {
            await view.Image.DOFade(0, _data.Time);
        }
    }
}