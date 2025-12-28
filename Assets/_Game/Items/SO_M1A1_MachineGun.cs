using UnityEngine;

[CreateAssetMenu(fileName = "NewM1A1_MachineGunItem", menuName = "Game/M1A1_MachineGun")]
public class M1A1_MachineGunItemData : ItemData
{
    public float RecoilDuration;
    public float HoldDuration;
    public float ReturnDuration;
    
    public float FireRange;
    public Vector3 FirePoint;

    public AudioSource AudioSourcePrefab;
    public AudioClip FireSound;
    public float AudioRange;
}
