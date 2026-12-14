using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;
using System.Diagnostics;

public class GameStoreScene : MonoBehaviour
{

    public GameObject blockSelected;
    public GameObject gooseSelected;

    public string blockScene = "blockblaster";
    public string rollScene = "RollaGoose";


    private string selectedLevel = "";

    public void CapitolWindows() // OPENS WINDOWS OS
    {
        SceneManager.LoadScene("CapitolWindows");
    }

    public void StartBlock() // STARTS BLOCKBUSTER
    {
        SaveState.lastScene = "Blockblaster";
        SceneManager.LoadScene("BlockblasterMain");
        //WindowManager.instance.startBlockblaster.SetActive(true);
    }

    public void StartGoose() // START ROLL A MAZE
    {
        SaveState.lastScene = "Rollagoose";
        SceneManager.LoadScene("rollagoose");
    }

    

    public void SelectBlock()
    {
        blockSelected.SetActive(true);
        gooseSelected.SetActive(false);
        selectedLevel = blockScene;
        
    }

    public void SelectGoose()
    {
        blockSelected.SetActive(false);
        gooseSelected.SetActive(true);
        selectedLevel = rollScene;
    }

    // public void LaunchTweakScene()
    // {
    //     WindowManager.pendingWindows = "Explorer";
    //     SceneManagerScript.instance.WindowsOS();
    // }

    public void Play()
    {
        if (string.IsNullOrEmpty(selectedLevel))
        {
            UnityEngine.Debug.Log("select a level");
            return;
        }

        else
        {
            SceneManager.LoadScene(selectedLevel);
        }
    }
}
