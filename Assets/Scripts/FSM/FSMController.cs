using System.Collections.Generic;

namespace DefaultNamespace.FSM
{
    public enum StateType
    {
        IDLE, MOVE, ATTACK, DEATH, FOLLOW, HIT
    }

    public class FSMController
    {
        public StateBase currentState;
        public Dictionary<StateType, StateBase> loadedStates = new Dictionary<StateType, StateBase>();

        public void AddState(StateType stateType, StateBase stateBase)
        {
            if(loadedStates.ContainsKey(stateType)) return;
            loadedStates.Add(stateType, stateBase);
        }

        public void SetState(StateType stateType)
        {
            if (currentState == loadedStates[stateType]) return;
            currentState?.onExit();
            currentState =  loadedStates[stateType];
            currentState.onEnter();
        }

        public void onTick()
        {
            currentState?.onUpdate();
        }

    }
}