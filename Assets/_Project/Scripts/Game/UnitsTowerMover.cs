using System.Collections.Generic;
using DG.Tweening;
using Project.StaticData;
using Project.UI.Views;
using UnityEngine;
using Enumerable = System.Linq.Enumerable;

namespace Project.Game
{
    public class UnitsTowerMover
    {
        private readonly UnitsTowerMoverData _data;

        public UnitsTowerMover(UnitsTowerMoverData data)
        {
            _data = data;
        }

        public void ShiftElementsDown(IEnumerable<UIUnitView> units, int startIndex)
        {
            float elementHeight = 0f;

            var uiUnitViews = units as UIUnitView[] ?? Enumerable.ToArray(units);
            
            if (uiUnitViews.Length > 0)
            {
                elementHeight = uiUnitViews[0].RectTransform.rect.height;
            }
    
            Sequence shiftSequence = DOTween.Sequence();
    
            for (int i = startIndex; i < uiUnitViews.Length; i++)
            {
                var element = uiUnitViews[i];
        
                Vector3 position = element.transform.position;
                position.y -= elementHeight;
        
                shiftSequence.Join(element.transform.DOMoveY(position.y, _data.MoveTime)
                    .SetEase(_data.MoveEase));
            }
    
            shiftSequence.Play();
        }
    }
}