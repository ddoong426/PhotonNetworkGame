using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [Header("과열 시스템 UI")]
    public GameObject overHeatTextObject;   // Canvas UI에서 사용하지 않는 오브젝트는 비활성화 하는 것이 성능 상 더 효율적.
    public Slider currentWeaponSlider;

    public WeaponSlot[] allWeaponSlots;
    private int currentWeaponIndex;

    [Header("죽음 화면")]
    public GameObject deathScreenObject;
    public TMP_Text deathText;

    [Header("플레이어")]
    public TMP_Text playerHPText;   // Scene에서 HP_txt 연결해줄 것
    public void ShowDeathMessage(string killer)
    {
        deathScreenObject.SetActive(true);
        deathText.text = $"플레이어가 {killer}에게 죽었습니다.";
    }

    public void SetWeaponSlot(int weaponIndex)
    {
        currentWeaponIndex = weaponIndex;

        for (int i = 0; i < allWeaponSlots.Length; i++)
        {
            SetWeaponSlot(allWeaponSlots[i], 0.5f);
        }

        SetWeaponSlot(allWeaponSlots[currentWeaponIndex], 1f);
    }

    private void SetWeaponSlot(WeaponSlot weaponSlot, float alphaValue)
    {
        SetImageAlpha(weaponSlot.weaponImage, alphaValue);
        SetTextImageAlpha(weaponSlot.weaponNumber, alphaValue);
    }

    private void SetImageAlpha(Image image, float alphaValue)
    {
        Color color = image.color;
        color.a = alphaValue;
        image.color = color;
    }

    private void SetTextImageAlpha(TMP_Text text, float alphaValue)
    {
        Color color = text.color;
        color.a = alphaValue;
        text.color = color;
    }
}

[System.Serializable]
public class WeaponSlot
{
    public Image weaponImage;
    public TMP_Text weaponNumber;
}
