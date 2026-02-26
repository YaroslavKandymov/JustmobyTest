using Project.UI.Views;
using UnityEngine;

namespace Project.UI
{
    public class ScreenBoundsValidator
    {
        public bool IsWithinScreenBounds(UIUnitView unitView, float margin = 0f)
        {
            if (unitView == null)
                return false;

            var worldCorners = new Vector3[4];
            unitView.RectTransform.GetWorldCorners(worldCorners);

            var minY = float.MaxValue;
            var maxY = float.MinValue;

            for (int i = 0; i < 4; i++)
            {
                var screenPoint = new Vector2(worldCorners[i].x, worldCorners[i].y);

                minY = Mathf.Min(minY, screenPoint.y);
                maxY = Mathf.Max(maxY, screenPoint.y);
            }

            float screenTop = Screen.height - margin;

            return !(maxY > screenTop);
        }
    }
}