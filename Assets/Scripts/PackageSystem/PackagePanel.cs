using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.PackageSystem
{
    public class PackagePanel : MonoBehaviour
    {
        private static PackagePanel instance;

        public static PackagePanel Instance
        {
            get
            {
                return instance;
            }
        }

        public Transform UIMenu;
        public Transform UIMenuWeapon;
        public Transform UIMenuFood;
        public Transform UITabName;
        public Transform UICloseBtn;
        public Transform UICenter;
        public Transform UIScroolView;
        public Transform UIDetailPanel;
        public Transform UILeftBtn;
        public Transform UIRightBtn;
        public Transform UIDeletePanel;
        public Transform UIDeleteBackBtn;
        public Transform UIDeleteInfoText;
        public Transform UIDeleteConfirmBtn;
        public Transform UIBottomMenus;
        public Transform UIDeleteBtn;
        public Transform UIDetailBtn;

        public GameObject itemPrefab;

        private PackageLocalItem nowChosen;
        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            HideMe();
            InitBtn();
            UIDeletePanel.gameObject.SetActive(false);
            UIBottomMenus.gameObject.SetActive(true);
            RefreshUI();
        }

        private void OnEnable()
        {
            
        }

        public void ShowMe()
        {
            gameObject.SetActive(true);
            RefreshUI();
        }

        public void HideMe()
        {
            gameObject.SetActive(false);
        }

        private void InitBtn()
        {
            UIMenuWeapon.GetComponent<Button>().onClick.AddListener(onClickWeapon);
            UIMenuFood.GetComponent<Button>().onClick.AddListener(onClickFood);
            UICloseBtn.GetComponent<Button>().onClick.AddListener(onClickClose);
            UIDeleteBackBtn.GetComponent<Button>().onClick.AddListener(onClickDeleteBack);
            UIDeleteConfirmBtn.GetComponent<Button>().onClick.AddListener(onClickConfirm);
            UIDeleteBtn.GetComponent<Button>().onClick.AddListener(onClickDelete);
            UIDetailBtn.GetComponent<Button>().onClick.AddListener(onClickDetail);
        }

        private void RefreshUI()
        {
            RefreshScrollView();
        }

        private void RefreshScrollView()
        {
            RectTransform scroll = UIScroolView.GetComponent<ScrollRect>().content;
            for (int i = 0; i < scroll.childCount; i++)
            {
                Destroy(scroll.GetChild(i).gameObject);
            }

            List<PackageLocalItem> currentItem = PackageManager.Instance.GetActiveGameData();
            foreach (var item in currentItem)
            {
                GameObject obj = Instantiate(itemPrefab, scroll);
                PackageCell packageCell = obj.GetComponent<PackageCell>();
                packageCell.RefreshCell(item);
            }
        }
        
        private void onClickWeapon()
        {
            print("onClickWeapon");
        }
        
        private void onClickFood()
        {
            print("onClickFood");
        }

        private void onClickClose()
        {
            HideMe();
        }
        
        private void onClickDeleteBack()
        {
            print("onClickDeleteBack");
        }
        
        private void onClickConfirm()
        {
            print("onClickConfirm");
        }
        
        private void onClickDelete()
        {
            if(nowChosen == null) return;
            nowChosen.num -= 1;
            if (nowChosen.num <= 0)
            {
                PageageLocalData.Instance.items.Remove(nowChosen);
                RefreshUI();
            }
        }
        
        private void onClickDetail()
        {
            // 角色切换武器
            // print("现在装备的武器" + PlayerBattle.Instance.nowWeapon.name);
            // PlayerBattle.Instance.ChangeWeapon(PackageManager.Instance.GetItemById(nowChosen.id), nowChosen);
        }

        public void setChosen(PackageLocalItem item)
        {
            nowChosen = item;
        }
    }
}