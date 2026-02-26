using Project.EntryPoints;
using Project.Game;
using Project.Interfaces;
using Project.Save;
using Project.Services;
using Project.UI;
using Project.UI.Presenters;
using Project.UI.Views;
using UnityEngine;
using Zenject;

namespace Project.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private UIHub _uiHub;
        [SerializeField] private Transform _unitsPoolparent;
        
        public override void InstallBindings()
        {
            RegisterSaveSystem();
            RegisterUI();
            RegisterPools();
            RegisterGameDataProvider();
            RegisterUnitJumpAnimator();
            RegisterUnitsTowerMover();
            RegisterHoleHitValidator();
            RegisterTowerValidator();
            RegisterTower();
            RegisterScreenBoundsValidator();
            RegisterDropZoneValidator();
            RegisterUnitDestroyAnimator();
            RegisterPresenters();
            RegisterTowerSaveDataMediator();
            RegisterGameEntryPoint();
        }
        
        private void RegisterSaveSystem()
        {
            Container
                .Bind<SaveSystem>()
                .AsSingle();
        }

        private void RegisterUI()
        {
            var ui = Container.InstantiatePrefabForComponent<UIHub>(_uiHub);
            
            Container
                .Bind<UIHub>()
                .FromInstance(ui);
        }
        
        private void RegisterPools()
        {
            Container
                .Bind<ObjectPool<UIUnitView>>()
                .To<UnitsPool>()
                .AsSingle()
                .WithArguments(_unitsPoolparent);
        } 
        
        private void RegisterGameDataProvider()
        {
            Container
                .Bind<IGameDataProvider>()
                .To<GameDataConfigProvider>()
                .AsSingle();
        }
        
        private void RegisterUnitJumpAnimator()
        {
            Container
                .Bind<UnitJumpAnimator>()
                .AsSingle();
        }
        
        private void RegisterUnitsTowerMover()
        {
            Container
                .Bind<UnitsTowerMover>()
                .AsSingle();
        }
        
        private void RegisterTowerValidator()
        {
            Container
                .Bind<ITowerValidator>()
                .To<TowerPositionValidator>()
                .AsSingle();
        }
        
        private void RegisterHoleHitValidator()
        {
            Container
                .Bind<HoleHitValidator>()
                .AsSingle();
        }
        
        private void RegisterTower()
        {
            Container
                .Bind<Tower>()
                .AsSingle();
        }
        
        private void RegisterScreenBoundsValidator()
        {
            Container
                .Bind<ScreenBoundsValidator>()
                .AsSingle();
        }
        
        private void RegisterDropZoneValidator()
        {
            Container
                .Bind<DropZoneValidator>()
                .AsSingle();
        }
        
        private void RegisterUnitDestroyAnimator()
        {
            Container
                .Bind<UnitDestroyAnimator>()
                .AsSingle();
        }

        private void RegisterPresenters()
        {
            Container
                .Bind<GameScreenPresenter>()
                .AsSingle();
        }  
        
        private void RegisterTowerSaveDataMediator()
        {
            Container
                .Bind<TowerSaveDataMediator>()
                .AsSingle();
        }
        
        private void RegisterGameEntryPoint()
        {
            Container
                .BindInterfacesAndSelfTo<GameEntryPoint>()
                .AsSingle()
                .NonLazy();
        }
    }
}