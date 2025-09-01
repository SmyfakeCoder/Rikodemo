using System;

namespace DefaultNamespace
{
    public static class EnemyEvents
    {
        public static Action<Enemy> OnEnemyKilled;
        public static Action<EnemyBattle, float> OnEnemyHurtted;
    }
}