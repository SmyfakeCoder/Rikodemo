using UnityEngine;

namespace DefaultNamespace.FSM
{
    public class HITState:StateBase
    {
        public Animator animator;
        public Transform nowTrans;
        public Transform[] targets;
        private int currentTargetIndex = 0;
        private Vector3 currentTarget;
        private Transform playerPos;
        public FSMController fsm;
        private bool isWaiting = true;
        
        public HITState(Animator animator, Transform t, Transform target1, Transform target2, Transform playerPos, FSMController fsm)
        {
            this.animator = animator;
            nowTrans = t;
            targets = new Transform[2] { target1, target2 };
            currentTarget = targets[currentTargetIndex].position;
            this.playerPos = playerPos;
            this.fsm = fsm;
        }
        public override void onEnter()
        {
            animator.Play("hit_light_air");
            isWaiting = true;
        }

        public override void onUpdate()
        {
            if (isWaiting)
            {
                AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
                if (info.normalizedTime >= 1f)
                {
                    isWaiting = false;
                    fsm.SetState(StateType.MOVE); // 动画播完再切状态
                }
            }
        }

        public override void onExit()
        {
            Debug.Log("受击退出");
        }
    }
}