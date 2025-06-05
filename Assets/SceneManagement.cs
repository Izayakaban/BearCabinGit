using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        //DontDestroyOnLoad(gameObject);
        //DontDestroyOnLoad(this);
        
    }

    

    // Update is called once per frame
    void Update()
    {

    }

    public void LoadMenuScene()
    {
        SceneManager.LoadScene(0);
        FindObjectOfType<AudioManagement>().Stop("Morning");
    }

    public void LoadLevelScene()
    {
        SceneManager.LoadScene(1);
        FindObjectOfType<AudioManagement>().Stop("Morning");
    }
    public void LoadControlsScene()
    {
        SceneManager.LoadScene(5);
    }

    public void LoadWinScene()
    {
        SceneManager.LoadScene(2);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void LoadLoseScene()
    {
        SceneManager.LoadScene(3);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void LoadInfoScene()
    {
        SceneManager.LoadScene(4);
    }
}
