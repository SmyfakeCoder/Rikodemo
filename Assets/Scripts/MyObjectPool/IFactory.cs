namespace DefaultNamespace.MyObjectPool
{
    public interface IFactory<T>
    {
        T Create();
    }
}