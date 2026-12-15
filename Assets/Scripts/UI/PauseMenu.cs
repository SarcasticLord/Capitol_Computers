using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;

    [Header("UI elements")]
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private TextMeshProUGUI timerText;

    public static float gameTime = 0f;

    public static bool isPaused { get; private set; } = false;

    private void OnEnable()
    {
        pauseAction.action.performed += onPausePressed;
        pauseAction.action.Enable();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        pauseAction.action.performed -= onPausePressed;
        pauseAction.action.Disable();

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        Unpause();
        gameTime = 0;
    }

    private void FixedUpdate()
    {
        gameTime += Time.deltaTime;
        TimeSpan timespan = TimeSpan.FromSeconds(gameTime);
        UpdateTimer(timespan);
    }



    void onPausePressed(InputAction.CallbackContext pause)
    {
        if (pause.ReadValueAsButton())
        {
            if (isPaused == false)
            {
                //Freeze game and activate pause overlay
                pauseScreen.SetActive(true);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0f;
                isPaused = true;
            }
            else
            {
                Unpause();
            }
        }
    }
    
    private void Unpause()
    {
        pauseScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        isPaused = false;
    }


    private void UpdateTimer(TimeSpan time)
    {
        int hours = time.Hours;
        int minutes = time.Minutes; 
        int seconds = time.Seconds;

        //timerText.text = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        isPaused = false;
    }

    public static void ResetPause()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }

}
