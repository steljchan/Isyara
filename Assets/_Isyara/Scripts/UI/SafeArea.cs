using UnityEngine;
using UnityEngine.UIElements;

namespace Isyara.UI
{
    /// <summary>
    /// Menjauhkan isi UI dari notch / poni kamera dan garis home di HP.
    /// Nilai diambil dari Screen.safeArea lalu diubah ke satuan panel UI Toolkit.
    /// </summary>
    public static class SafeArea
    {
        /// <summary>Isi padding elemen sesuai sisi aman yang dipilih.</summary>
        public static void PasangPadding(VisualElement el, bool atas = true, bool bawah = true, bool samping = true)
        {
            if (el == null) return;
            el.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (!Hitung(el, out var a, out var b, out var ki, out var ka)) return;
                if (atas) Set(el.style.paddingTop, a, v => el.style.paddingTop = v);
                if (bawah) Set(el.style.paddingBottom, b, v => el.style.paddingBottom = v);
                if (samping)
                {
                    Set(el.style.paddingLeft, ki, v => el.style.paddingLeft = v);
                    Set(el.style.paddingRight, ka, v => el.style.paddingRight = v);
                }
            });
        }

        /// <summary>Jadikan tinggi elemen (spacer) = jarak aman di bawah layar.</summary>
        public static void PasangSpacerBawah(VisualElement el)
        {
            if (el == null) return;
            el.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (!Hitung(el, out _, out var b, out _, out _)) return;
                Set(el.style.height, b, v => el.style.height = v);
            });
        }

        static void Set(StyleLength sekarang, float nilai, System.Action<StyleLength> tulis)
        {
            // Hanya tulis jika berubah, supaya tidak memicu layout berulang.
            if (sekarang.keyword == StyleKeyword.Undefined && Mathf.Approximately(sekarang.value.value, nilai)) return;
            tulis(new StyleLength(nilai));
        }

        static bool Hitung(VisualElement el, out float atas, out float bawah, out float kiri, out float kanan)
        {
            atas = bawah = kiri = kanan = 0f;
            if (el.panel == null) return false;
            Rect sa = Screen.safeArea;
            // Screen: origin kiri-bawah. Panel: origin kiri-atas.
            Vector2 kiriAtas = RuntimePanelUtils.ScreenToPanel(el.panel, new Vector2(sa.xMin, Screen.height - sa.yMax));
            Vector2 kananBawah = RuntimePanelUtils.ScreenToPanel(el.panel, new Vector2(Screen.width - sa.xMax, sa.yMin));
            kiri = kiriAtas.x; atas = kiriAtas.y; kanan = kananBawah.x; bawah = kananBawah.y;
            return true;
        }
    }
}
