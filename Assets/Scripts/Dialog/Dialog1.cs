using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace.Task;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.Dialog
{
    public class Dialog1 : MonoBehaviour
    {
        public Text title;
        public Text content;
        public GameObject dialogUI;
        private TextAsset dialogContent;
        private List<string> dialogList = new List<string>();
        private int dialogIdx = 0;
        private bool isTyping = false;
        private Coroutine nowCoroutine;
        
        private void Start()
        {
            dialogContent = Resources.Load<TextAsset>("Text/dialog1");
            GetDialogList(dialogContent);
            title.text = dialogList[0];
            content.text = dialogList[1];
            TaskEvents.TackComplete += UpdateDialog;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E) && dialogIdx == dialogList.Count && !isTyping)
            {
                dialogIdx = 0;
                title.text = dialogList[dialogIdx];
                content.text = dialogList[dialogIdx + 1];
                dialogUI.SetActive(false);
                if (TaskProgress.Instance.completedTasks.Count == 0) StartFirstTask(1);
                else
                {
                    List<CurrentTask> l = TaskProgress.Instance.completedTasks;
                    StartFirstTask(Int32.Parse(l[l.Count - 1].taskId) + 1);
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.E) && title.gameObject.activeSelf)
            {
                if (isTyping)
                {
                    StopCoroutine(nowCoroutine);
                    isTyping = false;
                    content.text = dialogList[dialogIdx - 1];
                }
                else
                {
                    title.text = dialogList[dialogIdx];
                    content.text = "";
                    nowCoroutine = StartCoroutine(DialogCoroutine(++dialogIdx));
                    dialogIdx++;
                }
            }
        }

        private void UpdateDialog()
        {
            List<CurrentTask> l = TaskProgress.Instance.completedTasks;
            string dialogPath = string.Format("Text/dialog{0}",Int32.Parse(l[l.Count - 1].taskId) + 1);
            dialogContent = Resources.Load<TextAsset>(dialogPath);
            GetDialogList(dialogContent);
        }

        private void GetDialogList(TextAsset t)
        {
            dialogList.Clear();
            string[] s = t.text.Split("\n");
            foreach (var i in s)
            {
                dialogList.Add(i);
            }
        }

        IEnumerator DialogCoroutine(int nowIdx)
        {
            isTyping = true;
            for (int i = 0; i < dialogList[nowIdx].Length; i++)
            {
                content.text += dialogList[nowIdx][i];
                yield return new WaitForSeconds(0.2f);
            }
            isTyping = false;
        }

        private void StartFirstTask(int taskId)
        {
            TaskManager.Instance.StartTask(taskId.ToString());
        }
    }
}