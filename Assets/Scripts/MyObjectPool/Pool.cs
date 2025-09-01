using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace.MyObjectPool
{
    public class Pool<T> : IPool<T> where T : class
    {
        private readonly IFactory<T> _factory;
        private readonly Stack<T> _stack = new Stack<T>();
        private readonly HashSet<T> _pooled = new HashSet<T>();
        private readonly int _maxSize;
        private int _active;

        public Pool(IFactory<T> factory, int maxSize, int prewarm = 0)
        {
            _maxSize = maxSize;
            _factory = factory;

            for (int i = 0; i < prewarm; i++)
            {
                var obj = _factory.Create();
                _stack.Push(obj);
                _pooled.Add(obj);
                
            }
        }

        public T Get()
        {
            T obj = _stack.Count > 0? _stack.Pop() : _factory.Create();
            _pooled.Remove(obj);
            _active++;
            
            if(obj is IPooledObject p) p.OnSpawned();
            return obj;
        }

        public void Release(T obj)
        {
            if (obj == null) return;
            if(_pooled.Contains(obj)) return;
            if(obj is IPooledObject p) p.OnDespawned();
            _active--;
            _stack.Push(obj);
            _pooled.Add(obj);
            
        }

        public int CountInactive { get; }
        public int CountActive { get; }
    }
}