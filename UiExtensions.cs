using UnityEngine;

namespace tarkin.hideoutuirevamp
{
    internal static class UiExtensions
    {
        public static RectTransform RectTransform(this Component component)
        {
            if (component == null)
                return null;

            return component as RectTransform
                ?? component.transform as RectTransform
                ?? component.GetComponent<RectTransform>();
        }
    }
}
