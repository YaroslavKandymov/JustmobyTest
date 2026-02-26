using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Project.Game;
using Project.Interfaces;
using Project.StaticData;
using Project.UI.Views;
using R3;
using UnityEngine;

namespace Project.UI.Presenters
{
    public class GameScreenPresenter : UIScreenPresenter<GameScreenView>
    {
        private readonly GameScreenData _gameScreenData;
        private readonly IGameDataProvider _gameDataProvider;
        private readonly ObjectPool<UIUnitView> _unitsPool;
        private readonly Tower _tower;
        private readonly HoleHitValidator _holeHitValidator;
        private readonly ScreenBoundsValidator _screenBoundsValidator;
        private readonly UnitDestroyAnimator _unitDestroyAnimator;
        private readonly DropZoneValidator _dropZoneValidator;
        private readonly List<UIUnitView> _uiUnitViews = new();
        private readonly HashSet<UIUnitView> _unitSubscriptions = new();

        private CancellationTokenSource _textCancellationTokenSource;

        public GameScreenPresenter(UIHub hub,
            GameScreenData gameScreenData,
            IGameDataProvider gameDataProvider,
            ObjectPool<UIUnitView> factory,
            Tower tower,
            HoleHitValidator holeHitValidator,
            ScreenBoundsValidator screenBoundsValidator,
            UnitDestroyAnimator unitDestroyAnimator,
            DropZoneValidator dropZoneValidator) : base(hub)
        {
            _gameScreenData = gameScreenData;
            _gameDataProvider = gameDataProvider;
            _unitsPool = factory;
            _tower = tower;
            _holeHitValidator = holeHitValidator;
            _screenBoundsValidator = screenBoundsValidator;
            _unitDestroyAnimator = unitDestroyAnimator;
            _dropZoneValidator = dropZoneValidator;
        }

        public void Initialize()
        {
            var sprites = _gameDataProvider.GetSprites();

            foreach (var cube in sprites)
            {
                var unit = CreateUnit(cube);

                _uiUnitViews.Add(unit);
            }

            _holeHitValidator.Initialize(View.Hole);
            View.Text.DOFade(0, 0);

            _tower.UnitDestroyed
                .Subscribe(OnUnitDestroyed)
                .AddTo(Disposables);
            
            _tower.UnitLoaded
                .Subscribe(OnUnitLoaded)
                .AddTo(Disposables);

            Enable().Forget();
        }

        private void OnDragStarted(UIUnitView unitView)
        {
            if (_uiUnitViews.Contains(unitView) == false)
                return;

            unitView.transform.SetParent(View.transform);
            unitView.RectTransform.anchoredPosition = Vector2.zero;

            var prefab = CreateUnit(unitView.Image.sprite);

            var targetIndex = _uiUnitViews.IndexOf(unitView);
            _uiUnitViews.Insert(targetIndex, prefab);

            prefab.transform.SetSiblingIndex(targetIndex);
        }

        private void OnDragEnded(UIUnitView unit)
        {
            if (_uiUnitViews.Contains(unit) == false)
                return;
            
            _uiUnitViews.Remove(unit);

            if (_screenBoundsValidator.IsWithinScreenBounds(unit) == false)
            {
                unit.gameObject.SetActive(false);

                ShowText(_gameScreenData.ScreenBoundary.GetLocalizedString()).Forget();

                return;
            }
            
            if (_dropZoneValidator.CheckValidDropPosition(unit.RectTransform, View.DropZone))
            {
                if (_tower.TryAddUnit(unit) == false)
                {
                    unit.gameObject.SetActive(false);
                }
                else
                {
                    ShowText(_gameScreenData.CubeStayed.GetLocalizedString()).Forget();
                }
            }
            else
            {
               DestroyUnit(unit).Forget();
            }
        }

        private UIUnitView CreateUnit(Sprite sprite)
        {
            var prefab = _unitsPool.GetObject();
        
            prefab.transform.SetParent(View.Parent);
            prefab.Initialize(sprite);
            prefab.gameObject.SetActive(true);

            if (_unitSubscriptions.Contains(prefab) == false)
            {
                prefab.DragStarted
                    .Subscribe(OnDragStarted)
                    .AddTo(Disposables);

                prefab.DragEnded
                    .Subscribe(OnDragEnded)
                    .AddTo(Disposables);

                _unitSubscriptions.Add(prefab);
            }
        
            return prefab;
        }

        private async UniTaskVoid DestroyUnit(UIUnitView unit)
        {
            await _unitDestroyAnimator.Destroy(unit);
                
            ShowText(_gameScreenData.CubeDisappeared.GetLocalizedString()).Forget();
        }

        private void OnUnitDestroyed(Unit unit)
        {
            ShowText(_gameScreenData.CubeThrown.GetLocalizedString()).Forget();
        }

        private void OnUnitLoaded(UIUnitView view)
        {
            view.transform.SetParent(View.transform);
        }

        private async UniTaskVoid ShowText(string text)
        {
            _textCancellationTokenSource?.Cancel();
            _textCancellationTokenSource = new();

            View.Text.text = text;

            await View.Text.DOFade(1, _gameScreenData.TextShowTime)
                .WithCancellation(_textCancellationTokenSource.Token);

            await UniTask.WaitForSeconds(_gameScreenData.TextExistTime,
                cancellationToken: _textCancellationTokenSource.Token);

            await View.Text.DOFade(0, _gameScreenData.TextShowTime)
                .WithCancellation(_textCancellationTokenSource.Token);
        }
    }
}