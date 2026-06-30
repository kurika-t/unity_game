using UnityEngine;

namespace HideAndSeek
{
    // 視認ウィンドウ（縦長の窓）を作る。仕様フェーズ4に対応。
    // 画面中央に縦長の見える領域を残し、その左右を黒く覆う。
    // UI パッケージを使わず、OnGUI で黒帯を直接描画する。
    public class ViewingWindow : MonoBehaviour
    {
        [Tooltip("窓の幅（画面幅に対する割合）。0.3 なら画面の30%が見える。")]
        [Range(0.05f, 1f)]
        [SerializeField] private float windowWidth = 0.3f;

        [Tooltip("窓の中心の水平位置（0=左端, 0.5=中央, 1=右端）。フェーズ6で窓を動かすとき使う。")]
        [Range(0f, 1f)]
        [SerializeField] private float windowCenter = 0.5f;

        private Texture2D blackTexture;

        private void Awake()
        {
            // 黒1色のテクスチャを用意（これを引き伸ばして帯にする）
            blackTexture = new Texture2D(1, 1);
            blackTexture.SetPixel(0, 0, Color.black);
            blackTexture.Apply();
        }

        private void OnGUI()
        {
            float w = Screen.width;
            float h = Screen.height;

            float half = windowWidth * 0.5f;
            float windowLeftX  = Mathf.Clamp01(windowCenter - half) * w; // 窓の左ふち（ピクセル）
            float windowRightX = Mathf.Clamp01(windowCenter + half) * w; // 窓の右ふち（ピクセル）

            // 左の黒帯：画面左端〜窓の左ふち
            GUI.DrawTexture(new Rect(0f, 0f, windowLeftX, h), blackTexture);

            // 右の黒帯：窓の右ふち〜画面右端
            GUI.DrawTexture(new Rect(windowRightX, 0f, w - windowRightX, h), blackTexture);
        }
    }
}