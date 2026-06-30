using UnityEngine;

namespace HideAndSeek
{
    // 懐中電灯に照らされている間、だんだん小さくなって消えるお化け。
    public class GhostFade : MonoBehaviour
    {
        [Tooltip("光を当てているスポットライト（懐中電灯）。")]
        [SerializeField] private Light flashlight;

        [Tooltip("消える速さ。大きいほど早く消える。")]
        [SerializeField] private float fadeSpeed = 1f;

        [Tooltip("光が届く最大距離。")]
        [SerializeField] private float maxDistance = 20f;

        private Vector3 originalScale;
        private float shrink = 1f;  // 1=元の大きさ, 0=消滅

        private void Awake()
        {
            originalScale = transform.localScale;
            if (flashlight == null)
            {
                GameObject sl = GameObject.Find("Spot Light");
                if (sl != null) flashlight = sl.GetComponent<Light>();
            }
        }

        private void Update()
        {
            if (flashlight == null) return;

            if (IsInSpotlight())
            {
                // 照らされている間、だんだん縮む
                shrink -= fadeSpeed * Time.deltaTime;
                shrink = Mathf.Clamp01(shrink);
                transform.localScale = originalScale * shrink;

                if (shrink <= 0f)
                {
                    gameObject.SetActive(false);  // 完全に消える
                }
            }
        }

        // お化けが懐中電灯の光の中にいるか
        private bool IsInSpotlight()
        {
            Vector3 toGhost = transform.position - flashlight.transform.position;
            if (toGhost.magnitude > maxDistance) return false;
            float angle = Vector3.Angle(flashlight.transform.forward, toGhost);
            return angle < flashlight.spotAngle * 0.5f;
        }
    }
}