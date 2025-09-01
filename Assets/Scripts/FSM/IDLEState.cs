using UnityEngine;

namespace DefaultNamespace.FSM
{
    public class IDLEState:StateBase
    {
        public float timer = 3f;
        public FSMController fsm;
        private Animator _animator;
        public IDLEState(FSMController fsm, Animator animator)
        {
            this.fsm = fsm;
            _animator = animator;
        }

        public override void onEnter()
        {
            _animator.Play("idle");
        }

        public override void onUpdate()
        {
            if (timer >= 0)
            {
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    fsm.SetState(StateType.MOVE);
                }
            }
        }

        public override void onExit()
        {
            Debug.Log("idle推出");
        }
    }
}