using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Your Game Manager should keep track of the state of the elements in your game
// This includes things like score and win/lose conditions
public class GameManager : MonoBehaviour
{
    // UI Elements
    public Image blackScreenImage;
    public GameObject winScreen;

    PauseManager pM;
    
    // Counts
    private int collectibleCount;
    public int winCount = 12;

    public bool evidence1 = false;
    public bool evidence2 = false;
    public bool evidence3 = false;
    public bool evidence4 = false;
    public bool evidence5 = false;
    public bool evidence6 = false;
    public bool evidence7 = false;
    public bool evidence8 = false;

    // Game Elements
    public List<Collectible> collectibles;

    // Start is called before the first frame update
    void Start()
    {
        // Reset the UI for the start of the game
        blackScreenImage.color = Color.clear;
        pM = GetComponent<PauseManager>();
    }

    // Update is called once per frame
    void Update()
    {
        TrackCollectibles();
    }

    // Check our list of Collectibles to see if any of them have been collected by the player
    private void TrackCollectibles()
    {
        foreach (Collectible collectible in collectibles)
        {
            if (collectible.isCollected)
            {
                AddToCollectibleCount();
                Debug.Log("triggerCollect");
            }

            // If the collectible is destroyed, remove it from the list and start the loop over
            // Without this check, we will keep adding the same collectible to the count every time TrackCollectibles() is called
            if (collectible == null)
            {
                collectibles.Remove(collectible);
                break;
            }
        }
    }

    private void AddToCollectibleCount()
    {
        Debug.Log("Add to the Collectible Count!");

        collectibleCount++; // ++ adds one to the current value of an int variable

        Debug.Log($"New Collectible Count is {collectibleCount}");
    }

    private void GameOver()
    {
        Debug.Log("Game over!");
        winScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    public void Win()
    {
        if (collectibleCount >= winCount)
        {
            SceneManager.LoadScene("Win");
        }
        else
        {
            pM.NoEvidence();
            Debug.Log("check");
        }
    }

    public void Lose()
    {
        if (collectibleCount == winCount)
        {
            SceneManager.LoadScene("Lose");
        }
        else
        {
            pM.NoEvidence();
            Debug.Log("check");
        }
    }

    public void EvidenceCheck(int e)
    {
        if (e == 1)
        {
            evidence1 = true;
        }
        if (e == 2)
        {
            evidence2 = true;
        }
        if (e == 3)
        {
            evidence3 = true;
        }
        if (e == 4)
        {
            evidence4 = true;
        }
        if (e == 5)
        {
            evidence5 = true;
        }
        if (e == 6)
        {
            evidence6 = true;
        }
        if (e == 7)
        {
            evidence7 = true;
        }
        if (e == 8)
        {
            evidence8 = true;
        }
    }

    // These three functions can be added to buttons in editor to run them

    public void ExitGame()
    {
        Debug.Log("Exit Game to Main Menu");
        StartCoroutine(SceneLoadTimer(0));
    }
    public void StartGame()
    {
        Debug.Log("Start Game");
        StartCoroutine(SceneLoadTimer(1));
    }

    public void CloseApplication()
    {
        Debug.Log("Close Application");
        Application.Quit();
    }

    // This is a Coroutine! It allows us to execute code over a period of time rather than all at once
    // This one fades the alpha of the blackScreenImage rather than having it pop in
    IEnumerator SceneLoadTimer(int scene)
    {
        float timer = 0f; // Create a float to increment up over time
        float duration = 1f; // How long should the fade last?

        while(timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float lerp = timer / duration;

            blackScreenImage.color = Color.Lerp(Color.clear, Color.black, lerp);

            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.8f);

        SceneManager.LoadScene("GameScene");
    }
}