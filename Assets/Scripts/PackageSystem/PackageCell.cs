using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace.PackageSystem
{
    public class PackageCell : MonoBehaviour , IPointerClickHandler
    {
        public Transform UIIcon;
        public Transform UIHead;
        public Transform UINew;
        public Transform UISelect;
        public Transform UILevel;
        public Transform UIStars;
        public Transform UIDeleteSelect;
        
        public PackageItem packageItem;
        public PackageLocalItem packageLocalItem;
        private void Start()
        {
            
        }

        public void RefreshCell(PackageLocalItem packageLocalItem)
        {
            this.packageLocalItem = packageLocalItem;
            packageItem = PackageManager.Instance.GetItemById(packageLocalItem.id);
            Image img = UIIcon.GetComponent<Image>();
            Debug.Log(packageItem.imgPath);
            Sprite sprite = Resources.Load<Sprite>(packageItem.imgPath);
            img.sprite = sprite;
            UINew.gameObject.SetActive(packageLocalItem.isNew);
            Text text = UILevel.GetComponent<Text>();
            text.text = string.Format("Lv.{0}", packageLocalItem.lv.ToString());
            if (packageLocalItem.isEquipment)
            {
                print("发现装备的武器是"+packageLocalItem.id);
                UIHead.gameObject.SetActive(true);
            }
            else
            {
                UIHead.gameObject.SetActive(false);
            }
            GenerateStars(packageItem);
        }

        public void GenerateStars(PackageItem packageItem)
        {
            int starCount = packageItem.star;
            for (int i = 0; i < 5 - starCount; i++)
            {
                UIStars.GetChild(i).gameObject.SetActive(false);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            PackageDetailPanel.Instance.RefreshDetail(packageLocalItem, packageItem);
            PackagePanel.Instance.setChosen(packageLocalItem);
        }
    }
}