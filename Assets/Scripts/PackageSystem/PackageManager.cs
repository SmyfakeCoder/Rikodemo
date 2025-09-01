using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DefaultNamespace.PackageSystem;
using UnityEngine;

public class PackageManager : MonoBehaviour
{
   private static PackageManager instance;
   public static PackageManager Instance 
   {
      get
      {
         return instance;
      }
   }

   private void Awake()
   {
      instance = this;
   }

   public PackageTable GetStaticGameData()
   {
      PackageTable packageTable = Resources.Load<PackageTable>("TableData/PackageTable");
      return packageTable;
   }

   public List<PackageLocalItem> GetActiveGameData()
   {
      List<PackageLocalItem> l = PageageLocalData.Instance.LoadData();
      return l;
   }

   public PackageItem GetItemById(int id)
   {
      foreach (var item in GetStaticGameData().Datalist)
      {
         if (item.id == id)
         {
            return item;
         }
      }
      return null;
   }
   
   public PackageLocalItem GetLocalItemByUid(string uid)
   {
      foreach (var item in GetActiveGameData())
      {
         if (item.uid == uid)
         {
            return item;
         }
      }
      return null;
   } 
}
