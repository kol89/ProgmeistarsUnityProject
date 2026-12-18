using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public int bulletsPerShot;
    public int randomBulletsPerShotDelta;
    public float spreadRadius;
    public float randomSpreadRadiusDelta;
    public float recoil;
    [Tooltip("Counted in ticks (50 tps).")]
    public float reloadTime;
    public bool attackAutomatically;

    [Tooltip("1 - light\n 2 - heavy\n 3 - extra heavy\n(everything else is considered light).")]
    public int weightClass;

    [Tooltip("affects how much weapon slows the player **works only if weight class is 2 or 3**.")]
    public float weight;

    [Tooltip("Used to determine weapon type and trigger specific weapon behavior")]
    public string weaponName;

    [Tooltip("Used to determine weapon as other weapon variation (write in plural).")]
    public string weaponFamily;
}
