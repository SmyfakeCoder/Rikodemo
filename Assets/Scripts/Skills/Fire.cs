using System;
using DefaultNamespace.MyObjectPool;
using UnityEngine;

public class Fire : MonoBehaviour, IPooledObject
{
    public System.Action<Fire> OnDespawn;
    private ParticleSystem[] particleSystem;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        particleSystem = GetComponents<ParticleSystem>();
        print(particleSystem);
    }

    public void OnSpawned()
    {
        timer = 0f;
        gameObject.SetActive(true);
        foreach (var p in particleSystem)
        {
            p.Clear();
            p.Play();
        }
    }

    public void OnDespawned()
    {
        foreach (var p in particleSystem)
        {
            p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            gameObject.SetActive(false);
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 5f)
        {
            Despawn();
        }
        transform.Translate(Vector3.forward * Time.deltaTime * 20f);
    }
    
    
    public void Launch(Vector3 pos, Quaternion rot)
    {
        Debug.Log("launch");
        transform.SetPositionAndRotation(pos, rot);
        gameObject.SetActive(true);
    }
    
    public void Despawn() => OnDespawn?.Invoke(this);


}
