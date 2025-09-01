using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace.Task
{
    public enum TaskType
    {
        KILL, POSITION, ITEM
    }
    
    public class TaskLoadResult
    {
        public CurrentTask currentTask;
        public List<CurrentTask> completedTasks;
    }
    
    public class TaskProgress
    {
        private static TaskProgress instance = new TaskProgress();

        public static TaskProgress Instance
        {
            get
            {
                return instance;
            }
        }
        
        public CurrentTask currentTask;
        public List<CurrentTask> completedTasks;
        public void SaveTask()
        {
            if (currentTask != null)
            {
                string dataJson = JsonUtility.ToJson(this);
                PlayerPrefs.SetString("taskdata", dataJson);
                PlayerPrefs.Save();
            }
        }
        
        public TaskLoadResult LoadTask()
        {
            TaskLoadResult result = new TaskLoadResult();

            if(currentTask != null) 
            {
                result.currentTask = currentTask;
                result.completedTasks = completedTasks;
                return result;
            }

            if (PlayerPrefs.HasKey("taskdata"))
            {
                string dataJson = PlayerPrefs.GetString("taskdata");
                TaskProgress t = JsonUtility.FromJson<TaskProgress>(dataJson);
                currentTask = t.currentTask;
                completedTasks = t.completedTasks;

                result.currentTask = currentTask;
                result.completedTasks = completedTasks;
                return result;
            }
            else
            {
                Debug.Log("else");
                currentTask = null;
                completedTasks = new List<CurrentTask>();

                result.currentTask = currentTask;
                result.completedTasks = completedTasks;
                return result;
            }
        }
    }

    [Serializable]
    public class CurrentTask
    {
        public string taskId;
        public int currentCount;
        public int targetCount;
        public bool isCompleted;
        public TaskType taskType;
        public QuestState state;
    }
    
}