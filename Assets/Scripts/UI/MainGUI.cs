using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainGUI : MonoBehaviour
{
    public Button startButton;
    public Button quitButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startButton.onClick.AddListener(() =>
        {
            Debug.Log("click");
            SceneManager.LoadScene("MainScene");
        });
        
        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
