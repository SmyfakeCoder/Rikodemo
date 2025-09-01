using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public Image background;
    public Image realHP;
    public GameObject enemy;
    
    private EnemyBattle eb;
    private RectTransform rect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyEvents.OnEnemyHurtted += UpdateHealth;
        eb = enemy.GetComponent<EnemyBattle>();
        rect = realHP.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateHealth(EnemyBattle enemyBattle, float hp)
    {
        if (enemyBattle != eb) return;
        Debug.Log("掉血了");
        rect.sizeDelta = new Vector2(hp, rect.sizeDelta.y);
    }
}
