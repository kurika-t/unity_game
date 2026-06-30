using UnityEngine;

namespace HideAndSeek
{
    // スクーターを画面の同じ位置・同じ向きに固定する（FPSの武器表示と同じ）。
    // カメラの位置だけ追従し、向きはカメラの「左右の向き」に追従するが、
    // スクーター自体は常にカメラの正面・手元に表示される。
    public class ScooterHolder : MonoBehaviour
    {
        [SerializeField] private Transform targetCamera;

        // カメラからの相対位置（手元・前方）
        [SerializeField] private float forward = 0.8f;
        [SerializeField] private float down = 1f;

        // スクーターの向き補正（横向きなら 90 や 180 に）
        [SerializeField] private float rotationY = 0f;

        private void LateUpdate()
        {
            if (targetCamera == null) return;

            // 位置：カメラの前方・下方の手元に置く
            transform.position = targetCamera.position
                + targetCamera.forward * forward
                - Vector3.up * down;

            // 向き：カメラと同じ左右向き（首を振ると一緒に向く＝常に正面に見える）
            float camYaw = targetCamera.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0f, camYaw + rotationY, 0f);
        }
    }
}