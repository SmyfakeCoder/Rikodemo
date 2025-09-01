using System;
using UnityEngine;

namespace DefaultNamespace.Task
{
    public class TaskManager : MonoBehaviour
    {
        private TaskTable taskTable;
        private CurrentTask c;
        private static TaskManager instance;
        public static TaskManager Instance
        {
            get
            {
                return instance;
            }
        }

        private void Awake()
        {
            instance = this;
            taskTable = Resources.Load<TaskTable>("TaskTable");
            c = TaskProgress.Instance.LoadTask().currentTask;
            print("当前任务" + c.taskType);
            if(c != null)
            {
                if (c.taskType == TaskType.KILL)
                    {
                        EnemyEvents.OnEnemyKilled += HandleEnemyDeath;
                    }
            }
        }

        // private void OnEnable()
        // {
        //     EnemyEvents.OnEnemyKilled += HandleEnemyDeath;
        // }

        // private void OnDisable()
        // {
        //     EnemyEvents.OnEnemyKilled -= HandleEnemyDeath;
        // }

        public void StartTask(string id)
        {
            Quest q = GetQuestById(id);
            CurrentTask c = new ()
            {
                taskId = q.id,
                currentCount = 0,
                isCompleted = false,
                targetCount = q.targetCount,
                taskType = q.taskType,
                state =  QuestState.InProgress
            };
            
            TaskProgress.Instance.currentTask = c;
            TaskProgress.Instance.SaveTask();
            print("保存当前任务成功");
            print("玩家接取任务"+ c.taskId);
            if (c.taskType == TaskType.KILL) EnemyEvents.OnEnemyKilled += HandleEnemyDeath;
            else EnemyEvents.OnEnemyKilled -= HandleEnemyDeath;
        }

        public void AddProgress(string id, int amount)
        {
            
        }

        public Quest GetQuestById(string id)
        {
            Quest task = taskTable.taskList.Find(x => x.id == id);
            return task;
        }

        public void HandleEnemyDeath(Enemy enemy)
        {
            if (enemy is EnemyBattle)
            {
                c = TaskProgress.Instance.LoadTask().currentTask;
                c.currentCount++;
                TaskProgress.Instance.SaveTask();
                Debug.Log("当前进度"+c.currentCount);
                if (c.currentCount >= c.targetCount)
                {
                    Debug.Log("任务完成");
                    TaskProgress.Instance.completedTasks.Add(c);
                    Debug.Log(TaskProgress.Instance.completedTasks);
                    TaskProgress.Instance.currentTask = null;
                    TaskProgress.Instance.SaveTask();
                    TaskEvents.TackComplete?.Invoke();
                }
            }
        }
    }
}