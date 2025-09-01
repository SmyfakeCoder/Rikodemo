using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AOEDmg : MonoBehaviour
{
    private float checkTime = 1 / 60f;
    private float checkDuring = 20f;
    private float timer = 0f;
    private HashSet<PlayerBattle> recentlyInRange = new HashSet<PlayerBattle>();
    
    public GameObject player;

    private GameObject perfectAvoidPlayer;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("GetAOEDmg", 2);
        perfectAvoidPlayer = Resources.Load<GameObject>("Riko_Avoid");
    }

    // Update is called once per frame
    void Update()
    {

    }

    void StartChecking()
    {
        recentlyInRange.Clear();
        timer = 0;
        StartCoroutine(dmgCoroutine());
    }

    void GetAOEDmg()
    {
        print(recentlyInRange.Count);
        Collider[] colliders = Physics.OverlapSphere(transform.position, 5f, 1 << LayerMask.NameToLayer("Player"));
        if (recentlyInRange.Count != 0 && !colliders.Contains(player.GetComponent<Collider>()) &&
            player.GetComponent<PlayerBattle>().isAvoid)
        {
            if (GameObject.Find("Riko_Avoid(Clone)") == null)
            {
                GameObject obj = Instantiate(perfectAvoidPlayer, player.transform.position, player.transform.rotation);
                Destroy(obj, 3f);
            }
        }
        Invoke("GetAOEDmg", 2);
    }

    IEnumerator dmgCoroutine()
    {
        while (timer < 0.5f)
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, 5f, 1 << LayerMask.NameToLayer("Player"));
            if (colliders.Contains(player.GetComponent<Collider>()))
            {
                recentlyInRange.Add(player.GetComponent<PlayerBattle>());
            }

            timer += checkTime;
            yield return new WaitForSeconds(checkTime);
        }
        
    }
}
