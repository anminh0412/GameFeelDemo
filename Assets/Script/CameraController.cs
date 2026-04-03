using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Nhân vật hoặc object mà camera sẽ xoay theo (có thể là Player)")]
    [SerializeField] private Transform target;

    [Header("Rotation Settings")]
    [Tooltip("Hệ số chuyển đổi từ đơn vị khoảng cách trục X sang độ xoay Y")]
    [SerializeField] private float rotationMultiplier = 0.5f;
    [SerializeField] private float minRotationY = -5f;
    [SerializeField] private float maxRotationY = 5f;
    
    [Header("Smoothness")]
    [Tooltip("Tốc độ chuyển động mượt của camera")]
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Shake Settings")]
    [SerializeField] private float shakeDecay = 15f;
    private float _currentShakeIntensity;

    private float _currentRotationY;

    private Quaternion _initialRotation;

    private void Start()
    {
        _initialRotation = transform.rotation;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float targetY = target.position.x * rotationMultiplier;

        targetY = Mathf.Clamp(targetY, minRotationY, maxRotationY);

        _currentRotationY = Mathf.Lerp(_currentRotationY, targetY, Time.unscaledDeltaTime * smoothSpeed);

        Vector3 euler = _initialRotation.eulerAngles;
        Quaternion targetRotation = Quaternion.Euler(euler.x, euler.y + _currentRotationY, euler.z);

        if (_currentShakeIntensity > 0.01f)
        {
            Vector3 shakeRot = UnityEngine.Random.insideUnitSphere * _currentShakeIntensity;
            targetRotation *= Quaternion.Euler(shakeRot);
            _currentShakeIntensity = Mathf.Lerp(_currentShakeIntensity, 0f, Time.unscaledDeltaTime * shakeDecay);
        }

        transform.rotation = targetRotation;
    }

    public void Shake(float intensity)
    {
        _currentShakeIntensity = Mathf.Max(_currentShakeIntensity, intensity);
    }
}

