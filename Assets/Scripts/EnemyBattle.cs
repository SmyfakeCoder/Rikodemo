using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using DefaultNamespace.FSM;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBattle : Enemy
{

    private static EnemyBattle instance;

    public static EnemyBattle Instance
    {
        get
        {
            return instance;
        }
    }
    public GameObject elecAoeAttack;
    public GameObject FireAoeAttack;
    private float checkTime = 1 / 60f;
    private float checkDuring = 20f;
    private float timer = 0f;
    private float hittedTimer = 1f;
    private bool isInvincible = false;
    public HashSet<PlayerBattle> recentlyInRange = new HashSet<PlayerBattle>();
    public Animator animator;
    
    // Start is called before the first frame update


    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            animator.SetTrigger("ElecSkill");
        }
    }


    public void OnTriggerEnter(Collider other)
    {   
        if(isInvincible) return;
        if (other.gameObject.CompareTag("Weapon"))
        {
            // animator.SetTrigger("Hitted");
            print("受伤"+PlayerBattle.Instance.nowWeapon.atk);
            
            this.hp -= PlayerBattle.Instance.nowWeapon.atk;
            EnemyEvents.OnEnemyHurtted?.Invoke(this, hp);
            GetComponent<TestFSM>().EnemyHitted();
            StartCoroutine(InvincibleCoroutine());
            if (this.hp < 0) hp = 0;
        }
        if (this.hp <= 0)
        {
            EnemyDeath();
        }
    }

    public void ElecTrigger()
    {
        Vector3 targetPos = transform.position + transform.forward * 2f;
        GameObject elecObj = Instantiate(elecAoeAttack, targetPos, transform.rotation);
        Destroy(elecObj, 2f);
    }
    
    public void FireTrigger()
    {
        Vector3 targetPos = transform.position + transform.forward * 2f;
        GameObject elecObj = Instantiate(FireAoeAttack, targetPos, transform.rotation);
        Destroy(elecObj, 2f);
    }
    
    public void StartChecking()
    {
        print("checking");
        recentlyInRange.Clear();
        timer = 0;
        StartCoroutine(dmgCoroutine());
    }

    IEnumerator dmgCoroutine()
    {
        while (timer < 0.5f)
        {
            // float radius = GetComponent<Renderer>().bounds.extents.magnitude;
            Vector3 preTarget = transform.position + transform.forward * 2f;
            Collider[] colliders = Physics.OverlapSphere(preTarget, 2, 1 << LayerMask.NameToLayer("Player"));
            foreach (var collider in colliders)
            {   
                print(LayerMask.LayerToName(collider.gameObject.layer));
                if (LayerMask.LayerToName(collider.gameObject.layer) == "Player")
                {
                    recentlyInRange.Add(collider.gameObject.GetComponent<PlayerBattle>());
                }
            }
            timer += checkTime;
            yield return new WaitForSeconds(checkTime);
        }
        
    }
    
    private IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(hittedTimer);
        isInvincible = false;
    }

    private void DetechRigidBodyAndCollider()
    {
        GetComponent<Collider>().enabled = false;
        // GetComponent<Rigidbody>().isKinematic = true;
        transform.position = new Vector3(transform.position.x, -1.35f, transform.position.z);
    }

    private void EnemyDeath()
    {
        // gameObject.SetActive(false);
        DetechRigidBodyAndCollider();
        GetComponent<TestFSM>().EnemyDeath();
        EnemyEvents.OnEnemyKilled?.Invoke(this);
        Destroy(this.gameObject,5f);
    }
}
