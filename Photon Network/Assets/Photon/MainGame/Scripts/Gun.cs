using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GunType
{
    OverHeat,
    BulletType
}

public class Gun : MonoBehaviour
{
    private GunType type;
    private float maxHeat;

    public bool isAutomatic;
    public float fireCoolTime;
    public GameObject MuzzleFlash;
    public float heatPerShot;
    public float shootDistance;

    public int gunPower;
}
