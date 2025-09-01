namespace DefaultNamespace.MyObjectPool
{
    public interface IPooledObject
    {
        void OnSpawned();      // 从池取出后（启用前/后）做重置
        void OnDespawned();    // 归还池前清理
    }
}

