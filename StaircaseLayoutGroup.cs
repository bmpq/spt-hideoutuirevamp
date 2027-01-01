using System;
using System.Reflection.Metadata;
using UnityEngine;
using UnityEngine.UI;

namespace tarkin.hideoutuirevamp
{
    internal class StaircaseLayoutHelper : MonoBehaviour
    {
        public float spacing = -45f;
        public float staircaseOffset = 30f;

        private void OnEnable() => UpdatePositions();
        private void OnTransformChildrenChanged() => UpdatePositions();

        public void UpdatePositions()
        {
            var rt = GetComponent<RectTransform>();
            if (rt == null) return;

            int visibleIndex = 0;
            float maxX = 0f;
            float maxY = 0f;

            for (int i = rt.childCount - 1; i >= 0; i--)
            {
                var child = rt.GetChild(i).GetComponent<RectTransform>();
                if (child == null || !child.gameObject.activeSelf) continue;

                child.anchorMin = Vector2.zero;
                child.anchorMax = Vector2.zero;
                child.pivot = Vector2.zero;

                float x = visibleIndex * staircaseOffset;
                float y = visibleIndex * (child.rect.height + spacing);
                child.anchoredPosition = new Vector2(x, y);

                if (child.TryGetComponent<Image>(out var img))
                    img.raycastPadding = new Vector4(-7f, -1f, -0.5f, -7f); // idk what am i even trying to accomplish here bro

                maxX = Mathf.Max(maxX, x + child.rect.width);
                maxY = Mathf.Max(maxY, y + child.rect.height);
                visibleIndex++;
            }

            if (visibleIndex > 0)
            {
                rt.sizeDelta = new Vector2(maxX, maxY);
            }
        }
    }
}