using UnityEngine;
using System.Collections;

public class JuiceHitReaction : MonoBehaviour
{
    [Header("Hit Flash")]
    public Renderer[] targetRenderers;
    public Material flashMaterial;
    public float flashDuration = 0.05f;

    [Header("Hit Stop / Pause Time")]
    [Range(0f, 1f)] public float timeScaleDrop = 0f;
    public float timePauseDuration = 0.05f;

    [Header("Camera Shake")]
    public float shakeIntensity = 2f;

    private Coroutine _flashRoutine;
    private Material[] _originalMaterials;

    private void Start()
    {
        if (targetRenderers != null && targetRenderers.Length > 0)
        {
            _originalMaterials = new Material[targetRenderers.Length];
            for (int i = 0; i < targetRenderers.Length; i++)
            {
                if (targetRenderers[i] != null)
                {
                    _originalMaterials[i] = targetRenderers[i].material;
                }
            }
        }
    }

    public void PlayJuiceEffect(HitData hitData)
    {
        if (GameConfig.Instance != null && !GameConfig.Instance.UseJuice) return;

        DoHitFlash();
        DoHitStop();
        DoCameraShake();
    }

    private void DoHitFlash()
    {
        if (targetRenderers == null || targetRenderers.Length == 0 || flashMaterial == null) return;
        
        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] != null) targetRenderers[i].material = flashMaterial;
        }

        yield return new WaitForSecondsRealtime(flashDuration);

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] != null && _originalMaterials[i] != null)
                targetRenderers[i].material = _originalMaterials[i];
        }
    }

    private void DoHitStop()
    {
        if (timePauseDuration > 0f)
        {
            StartCoroutine(HitStopRoutine());
        }
    }

    private IEnumerator HitStopRoutine()
    {
        Time.timeScale = timeScaleDrop;
        yield return new WaitForSecondsRealtime(timePauseDuration);
        Time.timeScale = 1f;
    }

    private void DoCameraShake()
    {
        if (shakeIntensity <= 0f) return;
        if (Camera.main != null)
        {
            CameraController camController = Camera.main.GetComponent<CameraController>();
            if (camController != null)
            {
                camController.Shake(shakeIntensity);
            }
        }
    }
}
