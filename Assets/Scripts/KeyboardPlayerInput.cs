using UnityEngine;

namespace HideAndSeek
{
    /// <summary>
    /// キーボードでプレイヤーの回転をシミュレートする入力実装。
    ///
    /// このプロジェクトには新しい Input System パッケージが入っていないため、
    /// 古い方式（UnityEngine.Input）で実装する。
    /// 動かすには Project Settings の Active Input Handling を
    /// 「Both」または「Input Manager (Old)」にしておく必要がある（手順参照）。
    ///
    /// 矢印キー（←/→）または A/D キーで Yaw を増減させる。
    /// </summary>
    public class KeyboardPlayerInput : MonoBehaviour, IPlayerInput
    {
        [Tooltip("1秒あたりの回転速度（度／秒）")]
        [SerializeField] private float rotationSpeed = 60f;

        [Tooltip("左右の回転可動域の上限（度）。0 にすると無制限。")]
        [SerializeField] private float yawLimit = 90f;

        private float yaw;
        private float move;

        public float Yaw => yaw;
        public float Move => move;

        private void Awake()
        {
            Debug.Log("[KeyboardPlayerInput] 起動しました。Game ビューをクリックして ← / → を押してください。");
        }

        private void Update()
        {
            // キーを押した瞬間に1回だけログ（入力が届いているかの確認用）
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.LeftArrow) ||
                Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.A))
            {
                Debug.Log("[KeyboardPlayerInput] キー入力を検出しました。");
            }

            float input = 0f;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) input += 1f;
            if (Input.GetKey(KeyCode.LeftArrow)  || Input.GetKey(KeyCode.A)) input -= 1f;
            
            yaw += input * rotationSpeed * Time.deltaTime;

            if (yawLimit > 0f)
                yaw = Mathf.Clamp(yaw, -yawLimit, yawLimit);
            // ↑/↓（または W/S）で前後移動
            move = 0f;
            if (Input.GetKey(KeyCode.UpArrow)   || Input.GetKey(KeyCode.W)) move += 1f;
            if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) move -= 1f;
        }
    }
}
