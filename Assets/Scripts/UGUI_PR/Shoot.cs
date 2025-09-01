using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shoot : MonoBehaviour
{
    private Button shootButton;

    public GameObject ShooterObj;
    // Start is called before the first frame update
    void Start()
    {
        shootButton = GetComponent<Button>();
        Shooter s = ShooterObj.GetComponent<Shooter>();
        shootButton.onClick.AddListener(() =>
        {
             Shooter.Instance.Shoot();
             // s.Shoot();
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
