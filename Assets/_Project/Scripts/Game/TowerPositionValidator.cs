using Project.Interfaces;
using Project.UI.Views;
using UnityEngine;

namespace Project.Game
{
    public class TowerPositionValidator : ITowerValidator
    {
        public bool CanAddUnit(UIUnitView newUnit, UIUnitView lastUnit)
        {
            Vector3[] newUnitCorners = new Vector3[4];
            Vector3[] lastUnitCorners = new Vector3[4];

            newUnit.RectTransform.GetWorldCorners(newUnitCorners);
            lastUnit.RectTransform.GetWorldCorners(lastUnitCorners);

            float newUnitBottomY = float.MaxValue;

            foreach (Vector3 corner in newUnitCorners)
            {
                if (corner.y < newUnitBottomY)
                    newUnitBottomY = corner.y;
            }

            float lastUnitTopY = float.MinValue;

            foreach (Vector3 corner in lastUnitCorners)
            {
                if (corner.y > lastUnitTopY)
                    lastUnitTopY = corner.y;
            }

            if (newUnitBottomY > lastUnitTopY)
            {
                return true;
            }

            return false;
        }
    }
}