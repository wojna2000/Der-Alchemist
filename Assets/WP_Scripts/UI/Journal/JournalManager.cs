using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public enum PageSide
{
    Next, Previous
}

public enum JournalMode
{
    Recipe,
    Quest
}
public class JournalManager : MonoBehaviour
{
   [SerializeField] GameObject[] recipiesJournalSites;
   [SerializeField] GameObject[] questJournalSites;
   [SerializeField] GameObject[] modeInstruction;
   [SerializeField] GameObject notesSite;
   [SerializeField] NotesButton notesButton;

   [SerializeField] int numOfLastRecipePageUnlocked;
   [SerializeField] int numOfLastQuestPageUnlocked;

   [SerializeField] JournalMode activeJournalMode;

    bool journalOpen = false;

    int lastRecipePageOpened = 0;
    int lastQuestPageOpened = 0;

    [SerializeField] PlayerNotesPage playerNotesPage;

    private void OnEnable()
    {
        InputManager.Instance.OnRightClicked.action.performed += NextPage;
        InputManager.Instance.OnLeftClicked.action.performed += PreviousPage;

        InputManager.Instance.OnTABClicked.action.performed += SwitchJournal;
        InputManager.Instance.OnMKEyClicked.action.performed += ChangeJournalMode;



        playerNotesPage.OnEnable();

    }

    private void OnDisable()
    {
        InputManager.Instance.OnRightClicked.action.performed -= NextPage;
        InputManager.Instance.OnLeftClicked.action.performed -= PreviousPage;

        InputManager.Instance.OnTABClicked.action.performed -= SwitchJournal;
        InputManager.Instance.OnMKEyClicked.action.performed -= ChangeJournalMode;



        playerNotesPage.OnDisable();
    }

    private void Start()
    {
        HidePages();
        notesSite.SetActive(false);

        notesButton.GiveNotesPage(notesSite);
    }
    void SwitchJournal(InputAction.CallbackContext context)
    {
        SwitchJournal(!journalOpen);
    }
   public void SwitchJournal(bool journalState)
    {
        HidePages();
        journalOpen = journalState;
        if (journalOpen)
        {
            ShowInstructions();
            if (activeJournalMode == JournalMode.Recipe)
            {
                recipiesJournalSites[lastRecipePageOpened].SetActive(true);
            }
            else if(activeJournalMode == JournalMode.Quest)
            {
                questJournalSites[lastQuestPageOpened].SetActive(true);
            }
        }
       
    }

    void NextPage(InputAction.CallbackContext context)
    {
        ChangePage(PageSide.Next);
    }

    void PreviousPage(InputAction.CallbackContext context)
    {
        ChangePage(PageSide.Previous);
    }
    void ChangePage(PageSide pageSide)
    {
        if (!journalOpen) return;
        if (activeJournalMode == JournalMode.Recipe)
        {

            if (pageSide == PageSide.Next)
            {
                lastRecipePageOpened++;
                if (lastRecipePageOpened > numOfLastRecipePageUnlocked)
                {
                    lastRecipePageOpened = numOfLastRecipePageUnlocked;
                }
                else
                {
                    HidePages();
                    recipiesJournalSites[lastRecipePageOpened].SetActive(true);
                }
            }
            else
            {
                lastRecipePageOpened--;
                if (lastRecipePageOpened < 0)
                {
                    lastRecipePageOpened = 0;
                }
                else
                {
                    HidePages();
                    recipiesJournalSites[lastRecipePageOpened].SetActive(true);
                }
            }
        }

        else if (activeJournalMode == JournalMode.Quest)
        {
            if (pageSide == PageSide.Next)
            {
                lastQuestPageOpened++;
                if (lastQuestPageOpened > numOfLastQuestPageUnlocked)
                {
                    lastQuestPageOpened = numOfLastQuestPageUnlocked;
                }
                else
                {
                    HidePages();
                    questJournalSites[lastQuestPageOpened].SetActive(true);
                }
            }
            else
            {
                lastQuestPageOpened--;
                if (lastQuestPageOpened < 0)
                {
                    lastQuestPageOpened = 0;
                }
                else
                {
                    HidePages();
                    questJournalSites[lastQuestPageOpened].SetActive(true);
                }
            }
        }

        ShowInstructions();
    }

    void HidePages()
    {
        foreach(var page in recipiesJournalSites)
        {
            page.SetActive(false);
        }

        foreach (var page in questJournalSites)
        {
            page.SetActive(false);
        }
        foreach (var instruction in modeInstruction)
        {
            instruction.SetActive(false);
        }
    }

    public void ResetNotes()
    {
        playerNotesPage.ResetNotesPage();
    }

    public void ChangeJournalMode(InputAction.CallbackContext context)
    {
        if (!journalOpen) return;
        Debug.Log("Changeing Journal Mode");
        if (activeJournalMode == JournalMode.Recipe)
        {
            activeJournalMode = JournalMode.Quest;
            SwitchJournal(true);
        }
        else if(activeJournalMode == JournalMode.Quest)
        {
            activeJournalMode = JournalMode.Recipe;
            SwitchJournal(true);
        }
    }

    void ShowInstructions()
    {
        foreach (var instruction in modeInstruction)
        {
            instruction.SetActive(true);
        }
    }

    public void NotesSwitch()
    {
        if(notesSite.activeSelf)
        {
            notesSite.SetActive(false);
        }
        else
        {
            notesSite.SetActive(true) ;
        }
    }
}
