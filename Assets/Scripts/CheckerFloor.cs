using UnityEngine;

namespace HideAndSeek
{
    // 床に市松模様（チェッカー柄）を自動で作って貼る。
    [RequireComponent(typeof(Renderer))]
    public class CheckerFloor : MonoBehaviour
    {
        [Tooltip("マスの数（縦横）。少ないほどマスが大きい。")]
        [SerializeField] private int squares = 8;

        [Tooltip("明るいマスの色。")]
        [SerializeField] private Color colorA = new Color(0.9f, 0.9f, 0.9f); // 白

        [Tooltip("暗いマスの色。")]
        [SerializeField] private Color colorB = new Color(0.6f, 0.6f, 0.65f); // 薄いグレー

        [Tooltip("テクスチャの解像度（大きいほど綺麗）。")]
        [SerializeField] private int resolution = 512;

        private void Start()
        {
            Texture2D tex = CreateCheckerTexture();
            Renderer rend = GetComponent<Renderer>();
            rend.material.mainTexture = tex;
        }

        private Texture2D CreateCheckerTexture()
        {
            Texture2D tex = new Texture2D(resolution, resolution);
            int cell = resolution / squares;  // 1マスのピクセル数

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    // マスの位置で色を交互に決める
                    int cx = x / cell;
                    int cy = y / cell;
                    bool isA = (cx + cy) % 2 == 0;
                    tex.SetPixel(x, y, isA ? colorA : colorB);
                }
            }

            tex.Apply();
            tex.filterMode = FilterMode.Point; // マスの境目をくっきりさせる
            return tex;
        }
    }
}