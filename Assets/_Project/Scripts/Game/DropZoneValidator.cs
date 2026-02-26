using UnityEngine;

namespace Project.Game
{
    public class DropZoneValidator
    {
        public bool CheckValidDropPosition(RectTransform rectTransform, RectTransform dropZone)
        {
            Vector3[] corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);

            foreach (Vector3 corner in corners)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(dropZone, corner, null) == false)
                {
                    return false;
                }
            }

            return true;
        }
    }
}