using Project.UI.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game
{
    public class HoleHitValidator
    {
        private const float OverlapThreshold = 0.3f;
        
        private Image _hole;
        
        public void Initialize(Image hole)
        {
            _hole = hole;
        }

        public bool CheckOverlap(UIUnitView unit)
        {
            float overlapPercentage = CheckSpriteOverlapWithHole(unit);

            return overlapPercentage >= OverlapThreshold;
        }

        private float CheckSpriteOverlapWithHole(UIUnitView unit)
        {
            RectTransform unitRect = unit.RectTransform;
            RectTransform holeRect = _hole.rectTransform;
            
            Sprite unitSprite = unit.Image.sprite;
            Sprite holeSprite = _hole.sprite;

            if (unitSprite == null || holeSprite == null)
            {
                return 0f;
            }

            Texture2D unitTexture = unitSprite.texture;
            Texture2D holeTexture = holeSprite.texture;

            Rect unitScreenRect = GetScreenRect(unitRect);
            Rect holeScreenRect = GetScreenRect(holeRect);

            Rect intersectionRect = IntersectRects(unitScreenRect, holeScreenRect);

            if (intersectionRect.width <= 0 || intersectionRect.height <= 0)
                return 0f;

            int sampleWidth = Mathf.Max(1, Mathf.RoundToInt(intersectionRect.width / 5));
            int sampleHeight = Mathf.Max(1, Mathf.RoundToInt(intersectionRect.height / 5));

            int overlappingPixels = 0;
            int totalSamples = 0;

            for (float x = intersectionRect.xMin; x < intersectionRect.xMax; x += sampleWidth)
            {
                for (float y = intersectionRect.yMin; y < intersectionRect.yMax; y += sampleHeight)
                {
                    Vector2 samplePoint = new Vector2(x, y);

                    Color unitColor = GetPixelColorFromSprite(unitRect, unitSprite, unitTexture, samplePoint);

                    Color holeColor = GetPixelColorFromSprite(holeRect, holeSprite, holeTexture, samplePoint);

                    if (unitColor.a > 0.1f && holeColor.a > 0.1f)
                    {
                        overlappingPixels++;
                    }

                    totalSamples++;
                }
            }

            return totalSamples > 0 ? (float)overlappingPixels / totalSamples : 0f;
        }

        private Color GetPixelColorFromSprite(RectTransform rectTransform, Sprite sprite,
            Texture2D texture, Vector2 screenPoint)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform, screenPoint, null, out Vector2 localPoint))
            {
                return Color.clear;
            }

            Rect rect = rectTransform.rect;

            float normalizedX = (localPoint.x - rect.x) / rect.width;
            float normalizedY = (localPoint.y - rect.y) / rect.height;

            if (normalizedX < 0 || normalizedX > 1 || normalizedY < 0 || normalizedY > 1)
                return Color.clear;

            Rect spriteRect = sprite.rect;

            int pixelX = (int)(spriteRect.x + normalizedX * spriteRect.width);
            int pixelY = (int)(spriteRect.y + normalizedY * spriteRect.height);

            if (pixelX < 0 || pixelX >= texture.width || pixelY < 0 || pixelY >= texture.height)
                return Color.clear;

            return texture.GetPixel(pixelX, pixelY);
        }

        private Rect GetScreenRect(RectTransform rectTransform)
        {
            Vector3[] corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);

            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = RectTransformUtility.WorldToScreenPoint(null, corners[i]);
            }

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var corner in corners)
            {
                minX = Mathf.Min(minX, corner.x);
                minY = Mathf.Min(minY, corner.y);
                maxX = Mathf.Max(maxX, corner.x);
                maxY = Mathf.Max(maxY, corner.y);
            }

            return new Rect(minX, minY, maxX - minX, maxY - minY);
        }

        private Rect IntersectRects(Rect a, Rect b)
        {
            float xMin = Mathf.Max(a.xMin, b.xMin);
            float xMax = Mathf.Min(a.xMax, b.xMax);
            float yMin = Mathf.Max(a.yMin, b.yMin);
            float yMax = Mathf.Min(a.yMax, b.yMax);

            return new Rect(xMin, yMin, Mathf.Max(0, xMax - xMin), Mathf.Max(0, yMax - yMin));
        }
    }
}