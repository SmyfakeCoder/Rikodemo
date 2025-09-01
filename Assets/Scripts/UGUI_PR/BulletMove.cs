using System;
using UnityEngine;

namespace DefaultNamespace.UGUI_PR
{
    public class BulletMove : MonoBehaviour
    {
        private void Update()
        {
            transform.Translate(Vector3.forward * Time.deltaTime * 50f);
        }
    }
}