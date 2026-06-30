using UnityEngine;

namespace HideAndSeek
{
    /// <summary>
    /// IPlayerInput から受け取った Yaw を、カメラの水平方向の向きに反映する。
    ///
    /// 【変更点】
    /// 同じ GameObject に付いている IPlayerInput（KeyboardPlayerInput など）を
    /// Awake で自動取得するようにした。これにより、インスペクタで
    /// Input Source を手動でドラッグ割り当てする必要がなくなる。
    ///
    /// プレイヤーが体を回す（＝Yaw が変化する）と、
    /// 仮想環境の見える部分が左右に動く。これがフェーズ6
    /// 「ユーザーの探索活動」の核となる動作。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PlayerViewController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2f;
        private IPlayerInput input;

        private void Awake()
        {
            // 同じ GameObject 上の IPlayerInput を実装したコンポーネントを自動取得。
            // GetComponent はインターフェース型でも検索できる。
            input = GetComponent<IPlayerInput>();

            if (input == null)
            {
                Debug.LogError(
                    "[PlayerViewController] 同じ GameObject に IPlayerInput を実装した " +
                    "コンポーネント（KeyboardPlayerInput など）が見つかりません。" +
                    "Add Component で追加してください。");
            }
        }

        private void Update()
        {
            if (input == null) return;

            // Y軸（鉛直軸）まわりの回転 = 水平方向の首振り。
            transform.localRotation = Quaternion.Euler(0f, input.Yaw, 0f);
            // 向いている方向へ前後移動（水平面のみ）
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();
            transform.position += forward * (input.Move * moveSpeed * Time.deltaTime);
        
        }
    }
}
