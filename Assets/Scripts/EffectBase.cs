using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using Unity.VisualScripting;
using UnityEngine;

public class EffectBase : MonoBehaviour
{
    private float checkTime = 1 / 60f;
    private float checkDuring = 20f;
    private float timer = 0f;
    private HashSet<PlayerBattle> recentlyInRange = new HashSet<PlayerBattle>();
    public int dmg;
    public GameObject player;
    public Transform preTarget;
    private GameObject perfectAvoidPlayer;

    public void Start()
    {
        perfectAvoidPlayer = Resources.Load<GameObject>("Riko_Avoid");
        player = GameObject.FindWithTag("Player");
    }

    public virtual void DoDmg()
    {
        PlayerInfo.Instance.hp -= dmg;
    }

    public void CheckPlayer()
    {
        print(recentlyInRange.Count);
        float radius = GetComponent<Renderer>().bounds.extents.magnitude;
        Collider[] colliders = Physics.OverlapSphere(transform.position, 2, 1 << LayerMask.NameToLayer("Player"));
        print("recentlyInRange.Count" + EnemyBattle.Instance.recentlyInRange.Count);
        if (EnemyBattle.Instance.recentlyInRange.Count != 0 && !colliders.Contains(player.GetComponent<Collider>()) &&
            player.GetComponent<PlayerBattle>().isAvoid)
        {
            if (GameObject.Find("Riko_Avoid(Clone)") == null)
            {
                GameObject obj = Instantiate(perfectAvoidPlayer, player.transform.position, player.transform.rotation);
                Destroy(obj, 3f);
            }
        }
    }
    
    public void StartChecking()
    {
        recentlyInRange.Clear();
        timer = 0;
        StartCoroutine(dmgCoroutine());
    }
    
    IEnumerator dmgCoroutine()
    {
        while (timer < 0.5f)
        {
            float radius = GetComponent<Renderer>().bounds.extents.magnitude;
            Collider[] colliders = Physics.OverlapSphere(transform.position, radius, 1 << LayerMask.NameToLayer("Player"));
            foreach (var collider in colliders)
            {   
                print(LayerMask.LayerToName(collider.gameObject.layer));
                if (LayerMask.LayerToName(collider.gameObject.layer) == "Player")
                {
                    recentlyInRange.Add(collider.gameObject.GetComponent<PlayerBattle>());
                    print(recentlyInRange.Count);
                }
            }
            
            timer += checkTime;
            yield return new WaitForSeconds(checkTime);
        }
        
    }
}
