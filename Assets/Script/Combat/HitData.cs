using UnityEngine;

[System.Serializable]
public struct HitData
{
    public int damage;
    public Vector3 hitDirection;
    public float knockbackForce;
    public float stunDuration;
    public GameObject instigator;
}
