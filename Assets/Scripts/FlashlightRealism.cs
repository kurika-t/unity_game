using UnityEngine;

namespace HideAndSeek
{
    [RequireComponent(typeof(Light))]
    public class FlashlightRealism : MonoBehaviour
    {
        [Tooltip("壁に近いときの角度（度）。狭く鋭い光。")]
        [SerializeField] private float minAngle = 15f;

        [Tooltip("壁から遠いときの角度（度）。広い光。")]
        [SerializeField] private float maxAngle = 50f;

        [Tooltip("壁に近いときの明るさ（はっきり）。")]
        [SerializeField] private float nearIntensity = 18f;

        [Tooltip("壁から遠いときの明るさ（ぼんやり）。")]
        [SerializeField] private float farIntensity = 6f;

        [Tooltip("この距離以下で最小・最も明るい（メートル）。")]
        [SerializeField] private float nearDistance = 1f;

        [Tooltip("この距離以上で最大・最もぼんやり（メートル）。")]
        [SerializeField] private float farDistance = 13f;

        [Tooltip("変化のなめらかさ。")]
        [SerializeField] private float smoothSpeed = 4f;

        [Tooltip("部屋の中心から壁までの距離。")]
        [SerializeField] private float roomHalfSize = 15f;

        private Light spotLight;
        private float currentAngle;
        private float currentIntensity;

        private void Awake()
        {
            spotLight = GetComponent<Light>();
            currentAngle = spotLight.spotAngle;
            currentIntensity = spotLight.intensity;
        }

        private void Update()
        {
            // 一番近い壁までの距離（向きには無関係）
            Vector3 pos = transform.position;
            float distToWallX = roomHalfSize - Mathf.Abs(pos.x);
            float distToWallZ = roomHalfSize - Mathf.Abs(pos.z);
            float nearestWall = Mathf.Min(distToWallX, distToWallZ);

            // 0(近い)〜1(遠い)に変換
            float t = Mathf.InverseLerp(nearDistance, farDistance, nearestWall);

            // 近い→狭い・明るい、遠い→広い・ぼんやり
            float targetAngle = Mathf.Lerp(minAngle, maxAngle, t);
            float targetIntensity = Mathf.Lerp(nearIntensity, farIntensity, t);

            // なめらかに変化
            currentAngle = Mathf.Lerp(currentAngle, targetAngle, smoothSpeed * Time.deltaTime);
            currentIntensity = Mathf.Lerp(currentIntensity, targetIntensity, smoothSpeed * Time.deltaTime);

            spotLight.spotAngle = currentAngle;
            spotLight.intensity = currentIntensity;
        }
    }
}