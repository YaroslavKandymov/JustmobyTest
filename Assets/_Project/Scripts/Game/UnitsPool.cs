using Project.StaticData;
using Project.UI.Views;
using UnityEngine;
using Zenject;

namespace Project.Game
{
    public class UnitsPool : ObjectPool<UIUnitView>
    {
        private readonly UnitsPoolData _unitsPoolData;
        
        public UnitsPool(DiContainer diContainer, Transform parent, UnitsPoolData unitsPoolData) : base(diContainer, parent)
        {
            _unitsPoolData = unitsPoolData;
        }

        public override void Initialize()
        {
            Initialize(_unitsPoolData.UIUnitView);
        }
    }
}