using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using ObservableCollections;
using Project.Game;
using Project.Interfaces;
using Project.Save;
using Project.UI.Views;
using R3;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Project.UI
{
    public class Tower : IDisposable
    {
        private const float MaxOffset = 0.5f;
        
        public Observable<Unit> UnitDestroyed => _unitDestroyed;
        public Observable<UIUnitView> UnitLoaded => _unitLoaded;
        public IObservableCollection<UIUnitView> Units => _units;

        private readonly UnitJumpAnimator _jumpAnimator;
        private readonly UnitsTowerMover _towerMover;
        private readonly ITowerValidator _towerValidator;
        private readonly HoleHitValidator _holeHitValidator;
        private readonly ObjectPool<UIUnitView> _unitPool;
        private readonly IGameDataProvider _gameDataProvider;
        private readonly CompositeDisposable _disposables = new();
        private readonly ObservableList<UIUnitView> _units = new();
        private readonly Subject<Unit> _unitDestroyed = new();
        private readonly Subject<UIUnitView> _unitLoaded = new();
        private readonly HashSet<UIUnitView> _unitsSubscribed = new();
        
        private Vector3 _unitStartPosition;

        public Tower(UnitJumpAnimator jumpAnimator, 
            UnitsTowerMover towerMover,
            ITowerValidator towerValidator,
            HoleHitValidator holeHitValidator,
            ObjectPool<UIUnitView> unitPool,
            IGameDataProvider gameDataProvider)
        {
            _jumpAnimator = jumpAnimator;
            _towerMover = towerMover;
            _towerValidator = towerValidator;
            _holeHitValidator = holeHitValidator;
            _unitPool = unitPool;
            _gameDataProvider = gameDataProvider;
        }

        void IDisposable.Dispose()
        {
            _disposables?.Dispose();
        }

        public void LoadUnits(IEnumerable<UnitSaveData> unitSaveDatas)
        {
            foreach (var saveData in unitSaveDatas)
            {
                var unit = _unitPool.GetObject();

                _unitLoaded?.OnNext(unit);

                var position = new Vector3(saveData.PositionX, saveData.PositionY, saveData.PositionZ);

                unit.transform.localPosition = position;
                unit.Initialize(_gameDataProvider.GetSpriteByName(saveData.SpriteName));

                unit.gameObject.SetActive(true);
                _units.Add(unit);
                
                SubscribeOnUnit(unit);
            }
        }

        public bool TryAddUnit(UIUnitView unitView)
        {
            if (_units.Count <= 0)
            {
                _units.Add(unitView);
                SubscribeOnUnit(unitView);

                return true;
            }

            if (_towerValidator.CanAddUnit(unitView, _units[^1]) == false) 
                return false;
            
            SetUnitToPosition(unitView).Forget();

            return true;
        }

        private async UniTaskVoid SetUnitToPosition(UIUnitView unitView)
        {
            RectTransform lastRect = _units[^1].RectTransform;
            RectTransform newRect = unitView.RectTransform;

            float lastUnitWidth = lastRect.rect.width * lastRect.lossyScale.x;
            float lastUnitHeight = lastRect.rect.height * lastRect.lossyScale.y;

            float newUnitHeight = newRect.rect.height * newRect.lossyScale.y;

            Vector3 basePosition = new Vector3(
                lastRect.position.x,
                lastRect.position.y + lastUnitHeight / 2 + newUnitHeight / 2,
                lastRect.position.z
            );

            float maxOffset = lastUnitWidth * MaxOffset;
            float randomOffset = Random.Range(-maxOffset, maxOffset);

            Vector3 targetPosition = new Vector3(
                basePosition.x + randomOffset,
                basePosition.y,
                basePosition.z
            );

            await _jumpAnimator.Jump(unitView.transform, targetPosition);
            
            _units.Add(unitView);

            SubscribeOnUnit(unitView);
        }

        private void SubscribeOnUnit(UIUnitView unitView)
        {
            if(_unitsSubscribed.Contains(unitView))
                return;
            
            unitView.DragStarted
                .Subscribe(OnDragStarted)
                .AddTo(_disposables);
            
            unitView.DragEnded
                .Subscribe(OnDragEnded)
                .AddTo(_disposables);

            _unitsSubscribed.Add(unitView);
        }

        private void OnDragStarted(UIUnitView unit)
        {
            if (_units.Contains(unit) == false)
                return;
            
            _unitStartPosition = unit.transform.position;
        }

        private void OnDragEnded(UIUnitView unit)
        {
            if (_units.Contains(unit) == false)
                return;
      
            if (_holeHitValidator.CheckOverlap(unit))
            {
                ProcessSuccessfulDrop(unit);
            }
            else
            {
                ReturnUnit(unit);
            }
        }

        private void ProcessSuccessfulDrop(UIUnitView unit)
        {
            int removedIndex = _units.IndexOf(unit);
    
            if (removedIndex < 0) 
                return;
    
            _units.RemoveAt(removedIndex);
            unit.gameObject.SetActive(false);
            
            _towerMover.ShiftElementsDown(_units, removedIndex);
            
            _unitDestroyed?.OnNext(Unit.Default);
        }

        private void ReturnUnit(UIUnitView unit)
        {
            unit.transform.position = _unitStartPosition;
        }
    }
}