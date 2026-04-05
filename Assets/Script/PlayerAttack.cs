using Other;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class PlayerAttack : MonoBehaviour
{
    [System.Serializable]
    public class SlashData
    {
        public int        damage;
        public float      knockbackForce = -1f;
        public float      stunDuration   = 0f;
        public GameObject vfxPrefab;
        public float      duration;
        public float      force;
        public bool       isFollowAuthor;
    }

    [Header("Combo Settings (Click)")]
    public List<SlashData> comboSlashes = new List<SlashData>(5);
    public float comboWindow = 0.25f;

    [Header("Hold Setting")]
    public SlashData holdSlash;
    public float holdThreshold    = 0.25f;
    public float holdAttackInterval = 1f;

    [Header("Final Charged Hit Multipliers")]
    public float finalForceMultiplier  = 15f;
    public int   finalDamageMultiplier = 3;

    [Header("Configs")]
    public float slowMotionMass = 0.5f;

    [HideInInspector] public bool IsChargingShot { get; private set; }

    private int   _currentComboIndex = -1;
    private float _lastSlashEndTime;
    private float _pressStartTime;
    private bool  _isHoldingButton;
    private bool  _isAttacking;
    private int   _holdAttackCount;
    private GameObject _activeVfx;
    private AttackComponent _attackComponent;
    private float _lastHoldAttackTime;

    private void Start()
    {
        _attackComponent = GetComponent<AttackComponent>();
        while (comboSlashes.Count < 5) comboSlashes.Add(new SlashData());
    }

    public void ProcessShootingGraphics() { }

    public void OnAttackPerformed(Movement player)
    {
        if (player.IsSprinting) return;

        _pressStartTime  = Time.time;
        _isHoldingButton = true;
        _holdAttackCount = 0;

        IsChargingShot         = true;
        player.RB.mass         = slowMotionMass;
        player.RB.linearDamping = 10f;
    }

    private void Update()
    {
        if (_isHoldingButton && !_isAttacking)
        {
            float held = Time.time - _pressStartTime;
            if (held > holdThreshold)
            {
                if (Time.time - _lastHoldAttackTime >= holdAttackInterval)
                {
                    _lastHoldAttackTime = Time.time;
                    _holdAttackCount++;
                    // Normal tick — standard damage & force
                    ExecuteAttack(holdSlash).Forget();
                }
            }
        }
    }

    public void OnAttackCanceled(Movement player)
    {
        float pressDuration = Time.time - _pressStartTime;
        _isHoldingButton = false;

        IsChargingShot         = false;
        player.RB.mass          = player.DefaultMass;
        player.RB.linearDamping = player.DefaultDrag;

        bool wasCharging = pressDuration >= holdThreshold && _holdAttackCount > 0;

        if (wasCharging)
        {
            // Final charged hit: force x15, damage x3
            int   baseDamage   = holdSlash != null ? holdSlash.damage : 0;
            float baseForce    = holdSlash != null ? holdSlash.force  : 0f;
            ExecuteAttack(holdSlash,
                forceOverride:  baseForce  * finalForceMultiplier,
                damageOverride: baseDamage * finalDamageMultiplier).Forget();
            _holdAttackCount = 0;
        }
        else
        {
            _holdAttackCount = 0;

            if (!_isAttacking && pressDuration < holdThreshold)
            {
                // Quick tap — combo chain
                float timeSinceLastSlash = Time.time - _lastSlashEndTime;
                if (timeSinceLastSlash < comboWindow && _currentComboIndex < 4)
                    _currentComboIndex++;
                else
                    _currentComboIndex = 0;

                ExecuteAttack(comboSlashes[_currentComboIndex]).Forget();
            }
        }
    }

    // ─── Core Attack ──────────────────────────────────────────────────────────
    // forceOverride / damageOverride: if <= 0, falls back to SlashData values.
    private async UniTask ExecuteAttack(SlashData data,
        float forceOverride  = -1f,
        int   damageOverride = -1)
    {
        if (data == null || data.vfxPrefab == null) return;

        _isAttacking = true;

        if (_attackComponent != null)
        {
            float force  = forceOverride  > 0f ? forceOverride  : data.force;
            int   damage = damageOverride > 0  ? damageOverride : data.damage;
            _attackComponent.Attack(damage, data.stunDuration, force);
        }

        _activeVfx = data.vfxPrefab.Spawn(transform.position, transform.rotation);
        if (_activeVfx != null)
        {
            _activeVfx.transform.position = transform.position;
            if (data.isFollowAuthor)
                _activeVfx.transform.SetParent(transform);
            _activeVfx.gameObject.SetActive(true);
        }

        await UniTask.WaitForSeconds(data.duration,
            cancellationToken: this.GetCancellationTokenOnDestroy());

        if (_activeVfx != null)
            _activeVfx.Despawn(1.5f);

        _lastSlashEndTime = Time.time;
        _isAttacking      = false;
    }
}
