using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "PackageTable", menuName = "mypackage/PackageTable")]
public class PackageTable : ScriptableObject
{
    public List<PackageItem> Datalist = new List<PackageItem>();
}

[Serializable]
public class PackageItem
{
    public int id;
    public int type;
    public int star;
    public int atk;
    public string name;
    public string description;
    public string skillDescription;
    public string imgPath;
}