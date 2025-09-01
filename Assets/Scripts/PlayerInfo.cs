using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerInfo : MonoBehaviour
    {
        private static PlayerInfo instance;

        public static PlayerInfo Instance
        {
            get
            {
                return instance;
            }
        }

        public int weaponId = 0;
        public int hp = 80;
        private void Awake()
        {
            instance = this;
        }

        public void RecoverHP(int recover)
        {
            hp = Mathf.Clamp(hp + recover, 0, 100);
            print("当前生命值" + hp);
        }

    }
}