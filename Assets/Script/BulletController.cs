using DG.Tweening;
using System.Collections.Generic;
using Other;
using UnityEngine;

public class BulletController : SimpleSingleton<BulletController>
{
    private class BulletData
    {
        public GameObject instance;
        public Vector3 lastPosition;
        public Tween tween;
    }

    [Header("Collision Settings")]
    public LayerMask collisionLayerMask;
    public float bulletHitRadius = 0.1f;

    [Header("DOTween Settings (Parabola)")]
    public float distanceMultiplier = 0.3f;
    public float arcHeightMultiplier = 0.15f;
    public float durationMultiplier = 0.05f;
    public float dropDepth = 50f;

    private List<BulletData> activeBullets = new();

    public void RegisterBullet(GameObject bullet)
    {
        if (bullet != null)
        {
            activeBullets.Add(new BulletData()
            {
                instance = bullet,
                lastPosition = bullet.transform.position
            });
        }
    }

    public void ShootArc(GameObject bullet, Vector3 shootDirection, float force, float customArcHeight = -1f)
    {
        if (bullet == null) return;
        bullet.SetActive(true);

        float targetDistance = force * distanceMultiplier;
        float duration = force * durationMultiplier;
        
        // Nếu truyền vào >= 0 thì lấy thông số đó làm chiều cao tuyệt đối, ngược lại thì nội suy theo lực bắn
        float arcHeight = customArcHeight >= 0f ? customArcHeight : (force * arcHeightMultiplier);

        Vector3 targetPos = bullet.transform.position + shootDirection * targetDistance;
        targetPos.y -= dropDepth;

        Tween bulletTween = bullet.transform.DOJump(targetPos, jumpPower: arcHeight + dropDepth, numJumps: 1, duration: duration)
            .SetEase(Ease.Linear)
            .OnComplete(() => {
                if (bullet.activeInHierarchy)
                {
                    bullet.gameObject.Despawn();
                }
            });

        BulletData existingData = activeBullets.Find(x => x.instance == bullet);
        if (existingData != null)
        {
            existingData.tween?.Kill();
            existingData.tween = bulletTween;
        }
        else
        {
            activeBullets.Add(new BulletData()
            {
                instance = bullet,
                lastPosition = bullet.transform.position,
                tween = bulletTween
            });
        }
    }

    public void UnregisterBullet(GameObject bullet)
    {
        for (int i = 0; i < activeBullets.Count; i++)
        {
            if (activeBullets[i].instance == bullet)
            {
                activeBullets[i].tween?.Kill();
                activeBullets.RemoveAt(i);
                break;
            }
        }
    }

    private void Update()
    {
        for (int i = activeBullets.Count - 1; i >= 0; i--)
        {
            BulletData data = activeBullets[i];
            
            if (data.instance == null || !data.instance.activeInHierarchy)
            {
                data.tween?.Kill();
                activeBullets.RemoveAt(i);
                continue;
            }

            Vector3 currentPosition = data.instance.transform.position;
            Vector3 direction = currentPosition - data.lastPosition;
            float distance = direction.magnitude;

            if (distance > 0)
            {
                if (Physics.SphereCast(data.lastPosition, bulletHitRadius, direction.normalized, out RaycastHit hit, distance, collisionLayerMask))
                {
                    data.tween?.Kill();
                    HandleCollision(data.instance, hit.collider);
                    
                    activeBullets.RemoveAt(i);
                    continue; 
                }
            }

            data.lastPosition = currentPosition;
        }
    }

    private void HandleCollision(GameObject bullet, Collider hitCollider)
    {
        Debug.Log($"Đạn {bullet.name} đã va chạm với {hitCollider.name}");
        bullet.gameObject.Despawn();
    }
}
