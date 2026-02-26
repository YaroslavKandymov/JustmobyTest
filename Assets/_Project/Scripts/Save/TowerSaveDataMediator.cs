using System;
using ObservableCollections;
using Project.UI;
using Project.UI.Views;
using R3;

namespace Project.Save
{
    public class TowerSaveDataMediator : IDisposable
    {
        private const string Key = "tower_save";
        
        private readonly SaveSystem _saveSystem;
        private readonly Tower _tower;
        private readonly CompositeDisposable _disposables = new();

        public TowerSaveDataMediator(SaveSystem saveSystem, Tower tower)
        {
            _saveSystem = saveSystem;
            _tower = tower;
        }

        void IDisposable.Dispose()
        {
            _disposables?.Dispose();
        }

        public void Initialize()
        {
            _saveSystem.Load<TowerSaveData>(Key, LoadTower);
           
            _tower.Units
                .ObserveChanged()
                .Subscribe(OnCollectionChanged)
                .AddTo(_disposables);
        }

        private void LoadTower(TowerSaveData towerSaveData)
        {
            _tower.LoadUnits(towerSaveData.Units);
        }

        private void OnCollectionChanged(CollectionChangedEvent<UIUnitView> units)
        {
            var saveData = new TowerSaveData();
                  
            foreach (var unit in _tower.Units)
            {
                var unitData = new UnitSaveData
                {
                    SpriteName = unit.Image.sprite.name,
                    PositionX = unit.transform.localPosition.x,
                    PositionY = unit.transform.localPosition.y,
                    PositionZ = unit.transform.localPosition.z
                };
       
                saveData.Units.Add(unitData);
            }
        
            _saveSystem.Save(Key, saveData);
        }
    }
}