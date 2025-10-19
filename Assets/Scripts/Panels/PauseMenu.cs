using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    [SerializeField] public static bool isPaused;
    void Start()
    {
        pauseMenu.SetActive(false);
        isPaused = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;   
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GoToCheckPoint()
    {
        GameObject cardsObject = GameObject.Find("Cards");
        if (cardsObject != null)
        {
            CardManager cardManager = cardsObject.GetComponent<CardManager>();
            if (cardManager != null)
                cardManager.ReturnCheckPoint();
            else
                Debug.LogError("CardManager script not found on the 'cards' GameObject.");
        }
        else
            Debug.LogError("GameObject named 'cards' not found in the scene.");

        GameObject player = GameObject.Find("Player");
        if (player != null) {
            PlayerMovement pMove = player.GetComponent<PlayerMovement>();
            if (pMove != null) {
                pMove.LoadCheckpoint();
            }
        }
        ResumeGame();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        ResumeGame();
    }

    IEnumerator TimeoutCoroutine()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        yield return new WaitForSeconds(8f);
        Debug.Log("Timeout end");
        isPaused = false;
    }
}
