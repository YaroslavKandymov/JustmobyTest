using Project.UI.Views;
using UnityEngine;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new UnitsPoolData", menuName = "StaticData/UnitsPoolData")]
    public class UnitsPoolData : ScriptableObject
    {
        public UIUnitView UIUnitView => _uiUnitView;

        [SerializeField] private UIUnitView _uiUnitView;
    }
}