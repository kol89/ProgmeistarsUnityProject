using UnityEngine;

[CreateAssetMenu(fileName = "BulletData", menuName = "Scriptable Objects/BulletData")]
public class BulletData : ScriptableObject
{
    public float damage;

    [Tooltip("Set to 0 to disable randomness.")]
    public bool damageIsAffectedBySpeed;

    public float size;

    [Tooltip("Set to 0 to disable randomness.")]
    public float randomSizeDelta;

    public float speed;

    [Tooltip("Set to 0 to disable randomness.")]
    public float randomSpeedDelta;

    [Tooltip("Set to 0 to disable explocion.")]
    public float explosionPower;

    [Tooltip("Set to 0 to disable randomness.")]
    public float randomExplosionPowerDelpa;

    [Tooltip("Set to 0 to disable recoil.")]
    public float recoilForce;

    [Tooltip("Set to 0 to disable randomness.")]
    public float randomRecoilForce;

    [Tooltip("Set to 0 to disable reflections.")]
    public int reflectionCount;

    [Tooltip("Don't work if dynamicPierce is enabled.")]
    public int staticPierceCount;

    [Tooltip("If bullet damage is bigger than entity health, the bullet pierces through it, losing some damage.")]
    public bool dynamicPierce;
}
