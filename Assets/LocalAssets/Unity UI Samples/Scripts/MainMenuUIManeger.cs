using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenuUIManeger : MonoBehaviour
{
    

    public Slider Progress;
    public GameObject mainMenu;
    public GameObject settingsMenu;
    public GameObject exitMenu;
    bool settingMenuisActive=false;
    bool exitMenuisActive = false;
    public void MaineSceneLoad()
    {
        mainMenu.SetActive(false);
        Progress.gameObject.SetActive(true);
        AsyncOperation operation = SceneManager.LoadSceneAsync("MainScene");
        StartCoroutine(LoadAsync(operation));
    }
   
    IEnumerator LoadAsync(AsyncOperation operation)
    {
       while(!operation.isDone) 
        {
         Progress.value = operation.progress;
            yield return null;
        }
    }

    public void SettingMenuActive()
    {
        if(!settingMenuisActive)
        {
            settingMenuisActive = true;
            mainMenu.SetActive(false);
            settingsMenu.SetActive(true);
        }
        else
        {
            settingsMenu.SetActive(false);
            mainMenu.SetActive(true);
            settingMenuisActive=false;
        }

    }
    
    public void ExitMenuActive()
    {
        if (!exitMenuisActive)
        {
            exitMenu.SetActive(true);
            mainMenu.SetActive(false);
            exitMenuisActive=true;
        }
        else
        {
            mainMenu.SetActive(true);
            exitMenu.SetActive(false);
            exitMenuisActive=false;
        }
    }
    public void QuitTheGame()
    {
        Application.Quit();
    }

}
