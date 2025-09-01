using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace.PackageSystem;
using UnityEngine;
using UnityEngine.UI;

public class PackageDetailPanel : MonoBehaviour
{

    private static PackageDetailPanel instance;
    public static PackageDetailPanel Instance
    {
        get
        {
            return instance;
        }
    }
    public Transform UIWeaponName;
    public Transform UIWeaponShortDesc;
    public Transform UIWeaponImage;
    public Transform UIWeaponFullDesc;
    public Transform UIWeaponCurrentLevel;
    public Transform UIWeaponStars;
    public Transform UIEquipBtn;
    public PackageLocalItem packageLocalItem;
    public PackageItem packageItem;
    
    private void Awake()
    {
        instance = this;
        UIEquipBtn.GetComponent<Button>().onClick.AddListener(onClickEquip);
    }

    public void RefreshDetail(PackageLocalItem packageLocalItem, PackageItem packageItem)
    {
        this.packageLocalItem = packageLocalItem;
        this.packageItem = packageItem;
        UIWeaponName.GetComponent<Text>().text = packageItem.name;
        UIWeaponShortDesc.GetComponent<Text>().text = packageItem.description;
        UIWeaponImage.GetComponent<Image>().sprite = Resources.Load<Sprite>(packageItem.imgPath);
        UIWeaponFullDesc.GetComponent<Text>().text = packageItem.skillDescription;
        UIWeaponCurrentLevel.GetComponent<Text>().text = string.Format("Lv.{0}/40",packageLocalItem.lv);
        GenerateStars(packageItem);
    }
    
    public void GenerateStars(PackageItem packageItem)
    {
        for (int i = 0; i < 5; i++)
        {
            UIWeaponStars.GetChild(i).gameObject.SetActive(true);
        }
        int starCount = packageItem.star;
        for (int i = 0; i < 5 - starCount; i++)
        {
            UIWeaponStars.GetChild(i).gameObject.SetActive(false);
        }
    }

    private void onClickEquip()
    {
        if (packageItem.type == 1 || packageItem.type == 2)
        {
            PlayerBattle.Instance.nowLocalWeapon.isEquipment = false;
            PlayerBattle.Instance.ChangeWeapon(packageItem, packageLocalItem);
            packageLocalItem.isEquipment = true;
            PageageLocalData.Instance.SaveData();
        }
        else
        {
            PlayerBattle.Instance.RecoverHP(20);
            packageLocalItem.num -= 1;
            if (packageLocalItem.num <= 0)
            {
                PageageLocalData.Instance.DeleteItem(packageLocalItem);
            }
        }
    }
}
