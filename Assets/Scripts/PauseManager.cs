using UnityEngine;

public class PauseManager: MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject Suspect1;
    public GameObject Suspect2;
    public GameObject Suspect3;
    public GameObject Suspect4;
    public GameObject evidenceCheck;
    
    [SerializeField] private bool escape = true;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;
        pauseMenu.SetActive(false);
        Suspect1.SetActive(false);
        Suspect2.SetActive(false);
        Suspect3.SetActive(false);
        Suspect4.SetActive(false);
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

    public void Sus1()
    {
        Debug.Log("worked");
        pauseMenu.SetActive(false);
        Suspect1.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;
    }
        public void Sus2()
    {
        Debug.Log("worked");
        pauseMenu.SetActive(false);
        Suspect2.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;
    }
        public void Sus3()
    {
        Debug.Log("worked");
        pauseMenu.SetActive(false);
        Suspect3.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;
    }
        public void Sus4()
    {
        Debug.Log("worked");
        pauseMenu.SetActive(false);
        Suspect4.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;
    }
    
    public void NoEvidence()
    {
        escape = true;
        Suspect1.SetActive(false);
        Suspect2.SetActive(false);
        Suspect3.SetActive(false);
        Suspect4.SetActive(false);
        pauseMenu.SetActive(true);
        evidenceCheck.SetActive(true);
    }

    public void PauseReturn()
    {
        escape = true;
        Suspect1.SetActive(false);
        Suspect2.SetActive(false);
        Suspect3.SetActive(false);
        Suspect4.SetActive(false);
        pauseMenu.SetActive(true);
    }
}
