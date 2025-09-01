using UnityEngine;

namespace DefaultNamespace.FSM
{
    public class FOLLOWState:StateBase
    {
        public Animator animator;
        public Transform nowTrans;
        public Transform[] targets;
        private int currentTargetIndex = 0;
        private Vector3 currentTarget;
        private Transform playerPos;
        public FSMController fsm;
        private float timer = 0;

        public FOLLOWState(Animator animator, Transform t, Transform target1, Transform target2, Transform playerPos, FSMController fsm)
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
            timer -= Time.deltaTime;
            nowTrans.rotation = Quaternion.LookRotation(playerPos.position - nowTrans.position);
            nowTrans.Translate(Vector3.forward * Time.deltaTime);
            if (Vector3.Distance(nowTrans.position, playerPos.position) > 10f)
            {
                fsm.SetState(StateType.MOVE);
            }
            
            if (Vector3.Distance(nowTrans.position, playerPos.position) < 2f && timer <= 0)
            {
                fsm.SetState(StateType.ATTACK);
                timer = 1f;
            }
            
        }

        public override void onExit()
        {
            Debug.Log("follow推出");
        }
    }
}