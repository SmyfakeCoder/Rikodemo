using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using DefaultNamespace.MyObjectPool;
using DefaultNamespace.PackageSystem;
using JetBrains.Annotations;
using UnityEngine;

public class PlayerBattle : MonoBehaviour
{   
    private bool canCombo = false;
    private Animator animator;
    private int comboIndex = 0;
    private float comboTimer = 0f;
    
    public Fire FireBall;
    public GameObject sword;
    public GameObject greatSword;
    public Collider weapon;
    public bool isAvoid = false;
    public PackageItem nowWeapon;
    public PackageLocalItem nowLocalWeapon;
    public int nowWeaponType;
    private static PlayerBattle instance;
    private Pool<Fire> firePool;
    private float fireTimer = 0f;
    Vector2 lastInputDir;
    public static PlayerBattle Instance
    {
        get
        {
            return instance;
        }
    }

    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
        var factory = new PrefabFactory<Fire>(FireBall, null);
        firePool = new Pool<Fire>(factory, 10, 2);
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        // FireBall = Resources.Load<GameObject>("Prefabs/Fire");
        weapon.enabled = false;
        List<PackageLocalItem> list = PackageManager.Instance.GetActiveGameData();
        PackageLocalItem item = list.FirstOrDefault(x => x.isEquipment);
        if (item != null)
        {
            nowWeapon = PackageManager.Instance.GetItemById(item.id);
            nowLocalWeapon = item;
            nowWeaponType = nowWeapon.type;
            weapon = nowWeaponType == 1 ? sword.GetComponent<Collider>():greatSword.GetComponent<Collider>();
        }
        else
        {
            nowWeapon = Resources.Load<PackageTable>("TableData/PackageTable").Datalist[0];
            nowLocalWeapon = list[0];
            nowWeaponType = nowWeapon.type;
            weapon = sword.GetComponent<Collider>();
        }
        Equip();
    }

    // Update is called once per frame
    void Update()
    {
        Attack();
        Avoid();
        Skills();
    }

    void Equip()
    {
        if (nowWeaponType == 1)
        {
            sword.SetActive(true);
            greatSword.SetActive(false);
            animator.SetInteger("nowWeapon", 1);
        }

        if (nowWeaponType == 2)
        {
            sword.SetActive(false);
            greatSword.SetActive(true);
            animator.SetInteger("nowWeapon", 2);
        }
    }

    bool CanAttack()
    {
        bool canAttack = animator.GetCurrentAnimatorStateInfo(0).IsName("IdleB") ||
                         animator.GetCurrentAnimatorStateInfo(0).IsName("Walk") ||
                         animator.GetCurrentAnimatorStateInfo(0).IsName("GS_Tree");

        return canAttack;
    }

    void Attack()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (CanAttack())
            {
                // 初始攻击
                comboIndex = 0;
                animator.SetTrigger("AttackTrigger");
                animator.SetInteger("ComboIndex", comboIndex);
                comboTimer = 0f;
            }
            else if (canCombo)
            {
                // 连招输入
                comboIndex++;
                comboIndex = Mathf.Clamp(comboIndex, 0, 4); // 最多3连
                animator.SetInteger("ComboIndex", comboIndex);
                canCombo = false; // 防止重复触发
                comboTimer = 0f;
            }
        }
    }

    void Avoid()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector2 inputDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (inputDir.sqrMagnitude > 0.01f)
                lastInputDir = inputDir.normalized;
            else
                lastInputDir = Vector2.down; // 默认方向

            animator.SetFloat("HorizontalDir", lastInputDir.x);
            animator.SetFloat("VerticalDir", lastInputDir.y);
            // animator.SetTrigger("roll");
            // animator.SetInteger("AvoidIndex",1);
            animator.SetTrigger("AvoidTrigger");
        }
    }

    void AvoidStart()
    {
        isAvoid = true;
    }

    void AvoidEnd()
    {
        isAvoid = false;
    }

    public void EnableComboWindow()
    {
        print("可以连招了");
        canCombo = true;  // 可以接招了（由动画事件调用）
        weapon.enabled = true;
    }

    public void DisableComboWindow()
    {
        print("结束接招");
        canCombo = false; // 结束接招窗口
        weapon.enabled = false;
    }
    
    public void ChangeWeapon(PackageItem packageItem, PackageLocalItem packageLocalItem)
    {
        print("切换武器");
        this.nowWeapon = packageItem;
        this.nowWeaponType = packageItem.type;
        this.nowLocalWeapon = packageLocalItem;
        Equip();
    }

    public void RecoverHP(int recover)
    {
        print("回复生命");
        PlayerInfo.Instance.RecoverHP(recover);
    }

    public void Skills()
    {
        fireTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Q) && fireTimer <= 0f)
        {
            animator.SetTrigger("Skill1");
        }
    }

    public void ShootFire()
    {
        if (fireTimer <= 0f)
        {
            Transform pt = transform.Find("ShootPoint");
            PlayerEvents.SkillColdDown?.Invoke();
            var f = firePool.Get();
            Debug.Log(f);
            f.OnDespawn = fb => firePool.Release(fb);
            f.Launch(pt.position, pt.rotation);
            fireTimer = 5f;
        }


    }

}
