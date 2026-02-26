using UnityEngine;

namespace Project.StaticData
{
    [CreateAssetMenu(fileName = "new UnitDestroyAnimatorData", menuName = "StaticData/UnitDestroyAnimatorData")]
    public class UnitDestroyAnimatorData : ScriptableObject
    {
        public float Time => _time;

        [SerializeField] private float _time;
    }
}