using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class ElecEffect : EffectBase
    {
        private static ElecEffect instance;

        public static ElecEffect Instance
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

        private void Start()
        {
            base.Start();
            CheckPlayer();
        }
    }
}