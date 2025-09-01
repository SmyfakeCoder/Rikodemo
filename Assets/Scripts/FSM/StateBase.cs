namespace DefaultNamespace.FSM
{
    public abstract class StateBase
    {
        public abstract void onEnter();
        public abstract void onUpdate();
        public abstract void onExit();
    }
}