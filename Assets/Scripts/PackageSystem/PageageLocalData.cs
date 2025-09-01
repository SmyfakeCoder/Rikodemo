using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace.PackageSystem
{
    public class PageageLocalData
    {
        private static PageageLocalData instance = new PageageLocalData();

        public static PageageLocalData Instance
        {
            get
            {
                return instance;
            }
        }

        public List<PackageLocalItem> items;

        public void SaveData()
        {
            string itemJSON = JsonUtility.ToJson(this);
            PlayerPrefs.SetString("localdata", itemJSON);
            PlayerPrefs.Save();
            Debug.Log("成功保存");
        }

        public List<PackageLocalItem> LoadData()
        {
            if (items != null) return items;
            if (PlayerPrefs.HasKey("localdata"))
            {
                Debug.Log("找到国王数据");
                string itemJSON = PlayerPrefs.GetString("localdata");
                PageageLocalData data = JsonUtility.FromJson<PageageLocalData>(itemJSON);
                items = data.items;
                Debug.Log(items.Count);
                return items;
            }
            else
            {
                items = new List<PackageLocalItem>();
                return items;
            }
        }

        public void DeleteItem(PackageLocalItem item)
        {
            items.Remove(item);
            Debug.Log("删除完成");
            SaveData();
        }
    }

    [Serializable]
    public class PackageLocalItem
    {
        public string uid;
        public int id;
        public int num;
        public int lv;
        public bool isNew;
        public bool isEquipment;
        
        public override string ToString()
        {
            return string.Format("id: {0}, num: {1}", id, num);
        }
    }
}