using Project.StaticData;
using UnityEngine;
using Zenject;

namespace Project.Installers
{
    [CreateAssetMenu(fileName = "new ConfigsInstaller", menuName = "StaticData/ConfigsInstaller", order = 0)]
    public class ConfigsInstaller : ScriptableObjectInstaller
    {
        [SerializeField] private GameScreenData _gameScreenData;
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private UnitJumpAnimationData _unitJumpAnimationData;
        [SerializeField] private UnitsTowerMoverData _unitsTowerMoverData;
        [SerializeField] private UnitsPoolData _unitsPoolData;
        [SerializeField] private UnitDestroyAnimatorData _unitDestroyAnimatorData;

        public override void InstallBindings()
        {
            RegisterGameScreenData();
            RegisterGameConfig();
            RegisterUnitJumpAnimationData();
            RegisterUnitsTowerMoverData();
            RegisterUnitsPoolData();
            RegisterUnitDestroyAnimatorData();
        }
        
        private void RegisterGameScreenData()
        {
            Container
                .BindInstance(_gameScreenData)
                .AsSingle();
        }
        
        private void RegisterGameConfig()
        {
            Container
                .BindInstance(_gameConfig)
                .AsSingle();
        } 
        
        private void RegisterUnitJumpAnimationData()
        {
            Container
                .BindInstance(_unitJumpAnimationData)
                .AsSingle();
        }
        
        private void RegisterUnitsTowerMoverData()
        {
            Container
                .BindInstance(_unitsTowerMoverData)
                .AsSingle();
        }
        
        private void RegisterUnitsPoolData()
        {
            Container
                .BindInstance(_unitsPoolData)
                .AsSingle();
        }   
        
        private void RegisterUnitDestroyAnimatorData()
        {
            Container
                .BindInstance(_unitDestroyAnimatorData)
                .AsSingle();
        }
    }
}