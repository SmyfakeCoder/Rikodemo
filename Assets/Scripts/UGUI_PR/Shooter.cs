using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bullet;
    private static Shooter instance;
    
    public static Shooter Instance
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

    public void Shoot()
    {
        GameObject obj = Instantiate(bullet);
        obj.transform.position = transform.position;
        obj.transform.rotation = transform.rotation;
        
        Destroy(obj,5f);
    }
}
