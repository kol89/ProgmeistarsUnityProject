using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    InputSystem_Actions controls;
    bool isPaused;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void Start()
    {
        // timeScale survives scene reloads, so always reset it
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (controls.UI.Cancel.WasPressedThisFrame())
        {
            SetPaused(!isPaused);
        }
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void SetPaused(bool value)
    {
        isPaused = value;
        pausePanel.SetActive(value);
        Time.timeScale = value ? 0f : 1f;
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void OnDestroy()
    {
        controls.Dispose();
    }
}
