using System.Threading;
using UnityEngine;

namespace DefaultNamespace.FSM
{
    public class MOVEState:StateBase
    {
        public Animator animator;
        public Transform nowTrans;
        public FSMController fsm;
        public Transform[] targets;
        private int currentTargetIndex = 0;
        private Vector3 currentTarget;
        private Transform playerPos;
        public MOVEState(Animator animator, Transform t, Transform target1, Transform target2, Transform playerPos, FSMController fsm)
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
            animator.Play("walk_front");
        }

        public override void onUpdate()
        {
            nowTrans.rotation = Quaternion.LookRotation(currentTarget - nowTrans.position);
            nowTrans.Translate(Vector3.forward * Time.deltaTime);
            if (Vector3.Distance(nowTrans.position, currentTarget) < 0.1f)
            {
                currentTargetIndex = (currentTargetIndex + 1) % 2;
                currentTarget = targets[currentTargetIndex].position;
                Debug.Log("切换目标");
            }

            if (Vector3.Distance(nowTrans.position, playerPos.position) < 10f)
            {
                fsm.SetState(StateType.FOLLOW);
            }
        }

        public override void onExit()
        {
            Debug.Log("move推出");
        }
    }
}