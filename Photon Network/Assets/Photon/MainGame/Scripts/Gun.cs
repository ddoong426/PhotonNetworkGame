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
    public GunType type;

    public bool isAutomatic;
    public float fireCoolTime;
    public GameObject MuzzleFlash;
    public float heatPerShot;
}
