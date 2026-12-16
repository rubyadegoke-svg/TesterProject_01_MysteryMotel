using UnityEngine;

public class PauseManager: MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject testMenu1;
    public GameObject evidenceCheck;
    
    [SerializeField] private bool escape = true;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;
        pauseMenu.SetActive(false);
        testMenu1.SetActive(false);
        evidenceCheck.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Escape)) && (escape))
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        Debug.Log("Pause Game");
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        Time.timeScale = 0;
        pauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        Debug.Log("Resume Game");
        pauseMenu.SetActive(false);
        evidenceCheck.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TestMenu1()
    {
        Debug.Log("worked");
        pauseMenu.SetActive(false);
        testMenu1.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;

    }
    
    public void NoEvidence()
    {
        escape = true;
        testMenu1.SetActive(false);
        pauseMenu.SetActive(true);
        evidenceCheck.SetActive(true);
    }

    public void PauseReturn()
    {
        escape = true;
        testMenu1.SetActive(false);
        pauseMenu.SetActive(true);
    }
}
