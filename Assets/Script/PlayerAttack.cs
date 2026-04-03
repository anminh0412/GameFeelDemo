using Other;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [System.Serializable]
    public class SlashData
    {
        public int damage;
        public GameObject vfxPrefab;
        public float duration;
    }

    [Header("Combo Settings (Click)")]
    public List<SlashData> comboSlashes = new List<SlashData>(5);
    public float comboWindow = 0.25f;
    
    [Header("Hold Setting")]
    public SlashData holdSlash;
    public float holdThreshold = 0.25f;

    [Header("Configs")]
    public float slowMotionMass = 0.5f;

    [HideInInspector] public bool IsChargingShot { get; private set; } // Giữ tên cũ để không hỏng StateMachine
    
    private int _currentComboIndex = -1;
    private float _lastSlashEndTime;
    private float _pressStartTime;
    private bool _isHoldingButton;
    private bool _isAttacking;
    private GameObject _activeVfx;
    private Coroutine _currentAttackCoroutine;

    private void Start()
    {
        // Đảm bảo list có đủ 5 phần tử nếu chưa set trong Inspector
        while (comboSlashes.Count < 5) comboSlashes.Add(new SlashData());
    }

    public void ProcessShootingGraphics()
    {
        // Hàm này để trống hoặc dùng cho hiệu ứng phụ, 
        // giữ lại để Movement.cs không báo lỗi nếu vẫn gọi.
    }

    public void OnAttackPerformed(Movement player)
    {
        if (player.IsSprinting) return; // Không thể khởi động tấn công khi đang lướt
        
        _pressStartTime = Time.time;
        _isHoldingButton = true;
        
        // Bắt đầu tính gồng/làm chậm
        IsChargingShot = true;
        player.RB.mass = slowMotionMass;
        player.RB.linearDamping = 10f;
    }

    private void Update()
    {
        // Kiểm tra xem có đang Holding không và có bị Sprint chặn không
        if (_isHoldingButton && !_isAttacking)
        {
            // Lấy reference player thông qua logic nội bộ hoặc đảm bảo an toàn
            // Tuy nhiên vì OnAttackPerformed đã chặn, ta chỉ cần check trạng thái gồng
            if (Time.time - _pressStartTime > holdThreshold)
            {
                // Kích hoạt nhát chém NHẤN GIỮ
                StartCoroutine(ExecuteAttack(holdSlash, true));
            }
        }
    }

    public void OnAttackCanceled(Movement player)
    {
        float pressDuration = Time.time - _pressStartTime;
        _isHoldingButton = false;

        // Trả lại trạng thái vật lý
        IsChargingShot = false;
        player.RB.mass = player.DefaultMass;
        player.RB.linearDamping = player.DefaultDrag;

        if (!_isAttacking && pressDuration < holdThreshold)
        {
            // Xử lý COMBO CLICK
            float timeSinceLastSlash = Time.time - _lastSlashEndTime;

            if (timeSinceLastSlash < comboWindow && _currentComboIndex < 4)
            {
                _currentComboIndex++;
            }
            else
            {
                _currentComboIndex = 0;
            }

            StartCoroutine(ExecuteAttack(comboSlashes[_currentComboIndex], false));
        }
    }

    private IEnumerator ExecuteAttack(SlashData data, bool canInterruptByRelease)
    {
        if (data == null || data.vfxPrefab == null) yield break;

        _isAttacking = true;
        
        // Spawn theo hướng mặt trước (transform.right trong 2.5D của bạn)
        // _activeVfx = Instantiate(data.vfxPrefab, transform.position, transform.rotation);
        _activeVfx = data.vfxPrefab.Spawn(transform.position, transform.rotation);
        _activeVfx.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < data.duration)
        {
            timer += Time.deltaTime;

            // Nếu là dạng nhấn giữ, cho phép ngắt khi buông nút
            if (canInterruptByRelease && !_isHoldingButton)
                break;

            yield return null;
        }

        if (_activeVfx != null) {
            _activeVfx.Despawn();
        }
        
        _lastSlashEndTime = Time.time;
        _isAttacking = false;
    }
}

