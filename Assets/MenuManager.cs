using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public GameObject titleSceen;
    public GameObject levelSelect;
    // Start is called before the first frame update
    void Start()
    {
        levelSelect.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(levelSelect)
        {
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                OnBackSelect();
            } 
        }
        
    }

    public void OnLevelSelect()
    {
        titleSceen.SetActive(false);
        levelSelect.SetActive(true);
    }

    public void OnQuitGameSelect()
    {
        #if (UNITY_EDITOR)
            UnityEditor.EditorApplication.isPlaying = false;
        #elif (UNITY_STANDALONE)
            Application.Quit()
        #elif (UNITY_WEBGL)
            SceneManager.LoadScene("QuitScene")
        #endif
    }

    public void OnBackSelect()
    {
        levelSelect.SetActive(false);
        titleSceen.SetActive(true);
    }

    public void OnLevelOneSelect()
    {
        SceneManager.LoadScene("LevelOne");
    }

    public void OnPorterLevelSelect()
    {
        SceneManager.LoadScene("PorterScene");
    }
}
