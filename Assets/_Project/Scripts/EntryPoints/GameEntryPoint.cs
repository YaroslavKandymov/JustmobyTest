using Project.Game;
using Project.Save;
using Project.UI.Presenters;
using Project.UI.Views;
using Zenject;

namespace Project.EntryPoints
{
    public class GameEntryPoint : IInitializable
    {
        private readonly GameScreenPresenter _gameScreenPresenter;
        private readonly ObjectPool<UIUnitView> _unitsPool;
        private readonly TowerSaveDataMediator _towerSaveDataMediator;

        public GameEntryPoint(GameScreenPresenter gameScreenPresenter, ObjectPool<UIUnitView> unitsPool, TowerSaveDataMediator towerSaveDataMediator)
        {
            _gameScreenPresenter = gameScreenPresenter;
            _unitsPool = unitsPool;
            _towerSaveDataMediator = towerSaveDataMediator;
        }

        public void Initialize()
        {
            _unitsPool.Initialize();
            _gameScreenPresenter.Initialize();
            _towerSaveDataMediator.Initialize();
        }
    }
}