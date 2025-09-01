namespace DefaultNamespace.MyObjectPool
{
    public interface IPool<T> where T : class
    {
        T Get();
        void Release(T obj);
        int CountInactive { get; }
        int CountActive { get; } 
    }
}