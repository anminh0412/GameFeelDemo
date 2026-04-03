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
        public float knockbackForce = -1f;
        public float stunDuration = 0f;
        public GameObject vfxPrefab;
        public float duration;
    }

    [Header("Combo Settings (Click)")]
    public List<SlashData> comboSlashes = new List<SlashData>(5);
    public float comboWindow = 0.25f;
    
    [Header("Hold Setting")]
    public SlashData holdSlash;
    public float holdThreshold = 0.25f;
    public float holdAttackInterval = 1f;

    [Header("Configs")]
    public float slowMotionMass = 0.5f;

    [HideInInspector] public bool IsChargingShot { get; private set; } 
    
    private int _currentComboIndex = -1;
    private float _lastSlashEndTime;
    private float _pressStartTime;
    private bool _isHoldingButton;
    private bool _isAttacking;
    private GameObject _activeVfx;
    private Coroutine _currentAttackCoroutine;
    private AttackComponent _attackComponent;
    private float _lastHoldAttackTime;

    private void Start()
    {
        _attackComponent = GetComponent<AttackComponent>();
        while (comboSlashes.Count < 5) comboSlashes.Add(new SlashData());
    }

    public void ProcessShootingGraphics()
    {
        
        
    }

    public void OnAttackPerformed(Movement player)
    {
        if (player.IsSprinting) return; 
        
        _pressStartTime = Time.time;
        _isHoldingButton = true;
        
        
        IsChargingShot = true;
        player.RB.mass = slowMotionMass;
        player.RB.linearDamping = 10f;
    }

    private void Update()
    {
        if (_isHoldingButton && !_isAttacking)
        {
            if (Time.time - _pressStartTime > holdThreshold)
            {
                if (Time.time - _lastHoldAttackTime >= holdAttackInterval)
                {
                    _lastHoldAttackTime = Time.time;
                    StartCoroutine(ExecuteAttack(holdSlash, true));
                }
            }
        }
    }

    public void OnAttackCanceled(Movement player)
    {
        float pressDuration = Time.time - _pressStartTime;
        _isHoldingButton = false;

        
        IsChargingShot = false;
        player.RB.mass = player.DefaultMass;
        player.RB.linearDamping = player.DefaultDrag;

        if (!_isAttacking && pressDuration < holdThreshold)
        {
            
            float timeSinceLastSlash = Time.time - _lastSlashEndTime;

            if (timeSinceLastSlash < comboWindow && _currentComboIndex < 4)
            {
                _currentComboIndex++;
            }
            else
            {
                _currentComboIndex = 0;
            }

            StartCoroutine(ExecuteAttack(comboSlashes[_currentComboIndex], false, _currentComboIndex));
        }
    }

    private IEnumerator ExecuteAttack(SlashData data, bool canInterruptByRelease, int comboIndex = -1)
    {
        if (data == null || data.vfxPrefab == null) yield break;

        _isAttacking = true;
        
        if (_attackComponent != null)
        {
            float finalStun = 0.25f;
            float finalForce = data.knockbackForce;

            if (comboIndex >= 0)
            {
                // Kiểm tra 4 đòn đầu và đòn cuối
                finalForce = (comboIndex < 4) ? 3f : 20f;
            }

            _attackComponent.Attack(finalStun, finalForce);
        }
        
        _activeVfx = data.vfxPrefab.Spawn(transform.position, transform.rotation);
        if (_activeVfx != null)
        {
            _activeVfx.gameObject.SetActive(true);
        }
        float timer = 0f;
        while (timer < data.duration)
        {
            timer += Time.deltaTime;

            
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


