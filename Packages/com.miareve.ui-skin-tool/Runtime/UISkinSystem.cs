using System;
using UnityEngine;
using UnityEngine.UI;

namespace Miareve.UISkinTool
{
    [CreateAssetMenu(menuName = "Miareve/UI Skin/Style Sheet", fileName = "UIStyleSheet")]
    public class UIStyleSheet : ScriptableObject
    {
        public Color primary = new Color(0.18f, 0.35f, 0.85f, 1f);
        public Color secondary = new Color(0.12f, 0.15f, 0.22f, 1f);
        public Color background = new Color(0.95f, 0.96f, 0.98f, 1f);
        public Color text = new Color(0.08f, 0.1f, 0.14f, 1f);
        public Color textOnPrimary = Color.white;
        [Min(1f)] public float cornerRadius = 12f;
        [Min(1f)] public float baseFontSize = 24f;
        [Min(0f)] public float elementSpacing = 12f;
    }

    public enum UISkinRole { Background, Primary, Secondary, Text, TextOnPrimary }

    [DisallowMultipleComponent]
    public class UISkinTarget : MonoBehaviour
    {
        public UIStyleSheet style;
        public UISkinRole role = UISkinRole.Primary;
        public bool applyToChildren = true;

        private void OnEnable() => Apply();

        public void Apply()
        {
            if (style == null) return;
            ApplyTo(transform);
            if (!applyToChildren) return;
            for (int i = 0; i < transform.childCount; i++)
                ApplyTo(transform.GetChild(i));
        }

        private void ApplyTo(Transform target)
        {
            var image = target.GetComponent<Image>();
            if (image != null) image.color = GetColor();

            var graphic = target.GetComponent<Graphic>();
            var text = target.GetComponent<TMPro.TMP_Text>();
            if (text != null) text.color = GetTextColor();
            else if (graphic != null && target.GetComponent<Image>() == null) graphic.color = GetTextColor();
        }

        private Color GetColor()
        {
            switch (role)
            {
                case UISkinRole.Background: return style.background;
                case UISkinRole.Secondary: return style.secondary;
                case UISkinRole.Text: return style.text;
                case UISkinRole.TextOnPrimary: return style.primary;
                default: return style.primary;
            }
        }

        private Color GetTextColor() => role == UISkinRole.Primary || role == UISkinRole.TextOnPrimary ? style.textOnPrimary : style.text;
    }

    public class UISkinButton : MonoBehaviour
    {
        public UIStyleSheet style;
        public UISkinRole role = UISkinRole.Primary;
        public void ApplySkin()
        {
            var target = GetComponent<UISkinTarget>();
            if (target == null) target = gameObject.AddComponent<UISkinTarget>();
            target.style = style;
            target.role = role;
            target.Apply();
        }
    }
}
