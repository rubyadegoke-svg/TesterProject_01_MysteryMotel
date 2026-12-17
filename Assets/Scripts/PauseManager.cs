using UnityEngine;

public class PauseManager: MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject Suspect1;
    public GameObject Suspect2;
    public GameObject Suspect3;
    public GameObject Suspect4;
    public GameObject evButton1;
    public GameObject evButton2;
    public GameObject evButton3;
    public GameObject evButton4;
    public GameObject evButton5;
    public GameObject evButton6;
    public GameObject evButton7;
    public GameObject evButton8;
    public GameObject evidenceCheck;
    public GameObject evidenceMenu;
    public GameObject suspectMenu;
    
    public GameManager gM;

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
    
    public void SuspectMenu()
    {
        pauseMenu.SetActive(false);
        suspectMenu.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;
    }
    public void EvidenceMenu()
    {
        pauseMenu.SetActive(false);
        evidenceMenu.SetActive(true);
        evidenceCheck.SetActive(false);
        escape = false;
        if (gM.evidence1)
        {
            evButton1.SetActive(true);
        }
        if (gM.evidence2)
        {
            evButton2.SetActive(true);
        }
        if (gM.evidence3)
        {
            evButton3.SetActive(true);
        }
        if (gM.evidence4)
        {
            evButton4.SetActive(true);
        }
        if (gM.evidence5)
        {
            evButton5.SetActive(true);
        }
        if (gM.evidence6)
        {
            evButton6.SetActive(true);
        }
        if (gM.evidence7)
        {
            evButton7.SetActive(true);
        }
        if (gM.evidence8)
        {
            evButton8.SetActive(true);
        }
    }

    public void Sus1()
    {
        Debug.Log("worked");
        suspectMenu.SetActive(false);
        Suspect1.SetActive(true);
    }
        public void Sus2()
    {
        Debug.Log("worked");
        suspectMenu.SetActive(false);
        Suspect2.SetActive(true);
    }
        public void Sus3()
    {
        Debug.Log("worked");
        suspectMenu.SetActive(false);
        Suspect3.SetActive(true);
    }
        public void Sus4()
    {
        Debug.Log("worked");
        suspectMenu.SetActive(false);
        Suspect4.SetActive(true);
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
        suspectMenu.SetActive(false);
        evidenceMenu.SetActive(false);
        evButton1.SetActive(false);
        evButton2.SetActive(false);
        evButton3.SetActive(false);
        evButton4.SetActive(false);
        evButton5.SetActive(false);
        evButton6.SetActive(false);
        evButton7.SetActive(false);
        evButton8.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void SuspectReturn()
    {
        suspectMenu.SetActive(true);
        Suspect1.SetActive(false);
        Suspect2.SetActive(false);
        Suspect3.SetActive(false);
        Suspect4.SetActive(false);
    }
}
