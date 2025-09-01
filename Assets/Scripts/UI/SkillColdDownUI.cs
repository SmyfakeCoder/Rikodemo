using System;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class SkillColdDownUI : MonoBehaviour
    {
        public Image fire;
        private float timer = 5f;
        private bool FireCD;
        private void Start()
        {
            PlayerEvents.SkillColdDown += FireColdDown;
        }

        private void Update()
        {
            if (FireCD)
            {
                timer += Time.deltaTime;
                if(timer >= 5) FireCD = false;
            }
            fire.fillAmount = timer / 5f;
        }

        private void FireColdDown()
        {
            timer = 0;
            FireCD = true;
        }
    }
}