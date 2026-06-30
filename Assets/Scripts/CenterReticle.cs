using UnityEngine;

namespace HideAndSeek
{
    // 画面中央に固定の照準（バッテン印）を表示する。
    // 視点が動いても中央の基準点が常に見えることで、映像酔いを軽減する。
    public class CenterReticle : MonoBehaviour
    {
        [Tooltip("バッテンの線の長さ（ピクセル）")]
        [SerializeField] private float size = 20f;

        [Tooltip("線の太さ（ピクセル）")]
        [SerializeField] private float thickness = 3f;

        [Tooltip("照準の色")]
        [SerializeField] private Color color = Color.white;

        private Texture2D lineTexture;

        private void Awake()
        {
            lineTexture = new Texture2D(1, 1);
            lineTexture.SetPixel(0, 0, color);
            lineTexture.Apply();
        }

        private void OnGUI()
        {
            float cx = Screen.width * 0.5f;   // 画面中央のX
            float cy = Screen.height * 0.5f;  // 画面中央のY

            // バッテン（×）を2本の斜め線で描く代わりに、
            // ここでは見やすい「＋」の十字で描画する。
            // 横線
            GUI.DrawTexture(new Rect(cx - size * 0.5f, cy - thickness * 0.5f, size, thickness), lineTexture);
            // 縦線
            GUI.DrawTexture(new Rect(cx - thickness * 0.5f, cy - size * 0.5f, thickness, size), lineTexture);
        }
    }
}