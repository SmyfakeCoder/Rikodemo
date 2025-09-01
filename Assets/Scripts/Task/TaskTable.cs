using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace.Task
{
    [CreateAssetMenu(menuName = "myTask/CreateTask", fileName = "TaskTable")]
    public class TaskTable:ScriptableObject
    {
        public List<Quest> taskList = new List<Quest>();
    }
    
    
    public enum QuestState { NotStarted, InProgress, Completed, Rewarded }
    
    [Serializable]
    public class Quest
    {
        public string id;
        public string title;
        public string description;
        public int targetCount;
        public int currentCount;
        public TaskType taskType;
    }
}