using UnityEngine;

[CreateAssetMenu(fileName = "WeaponConfig", menuName = "Scriptable Objects/WeaponConfig")]
public class WeaponConfig : ScriptableObject
{
    public GameObject projectilePrefab;
    public int clipSize = 3;
    public float reloadRate = 1f;
    public float velocity = 10f;
    public float range = 8f;
    public int bursts = 1;
}
