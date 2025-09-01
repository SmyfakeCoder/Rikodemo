using System;
using UnityEngine;

namespace DefaultNamespace.FSM
{
    public class TestFSM : MonoBehaviour
    {
        public FSMController fsm;
        private Animator _animator;
        public Transform t1;
        public Transform t2;
        public Transform playerPos;
        private void Awake()
        {
            fsm = new FSMController();
            _animator = GetComponent<Animator>();
            fsm.AddState(StateType.IDLE, new IDLEState(this.fsm, this._animator));
            fsm.AddState(StateType.MOVE, new MOVEState(this._animator, transform, t1,t2, playerPos, fsm));
            fsm.AddState(StateType.FOLLOW, new FOLLOWState(this._animator, transform, t1,t2, playerPos, fsm));
            fsm.AddState(StateType.ATTACK, new ATTACKState(this._animator, transform, t1,t2, playerPos, fsm));
            fsm.AddState(StateType.HIT, new HITState(this._animator, transform, t1,t2, playerPos, fsm));
            fsm.AddState(StateType.DEATH, new DEATHState(this._animator, transform, t1,t2, playerPos, fsm));
            fsm.SetState(StateType.IDLE);
        }

        private void Update()
        {
            fsm.onTick();
        }

        public void EnemyHitted()
        {
            fsm.SetState(StateType.HIT);
        }
        
        public void EnemyDeath()
        {
            fsm.SetState(StateType.DEATH);
        }
    }
}