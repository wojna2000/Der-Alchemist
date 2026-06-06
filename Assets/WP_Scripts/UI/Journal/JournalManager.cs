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
   [SerializeField] int numOfLastPageUnlocked;

   [SerializeField] JournalMode activeJournalMode;

    bool journalOpen = false;

    int lastPageOpened = 0;

    private void OnEnable()
    {
        InputManager.Instance.OnRightClicked.action.performed += NextPage;
        InputManager.Instance.OnLeftClicked.action.performed += PreviousPage;

        InputManager.Instance.OnTABClicked.action.performed += SwitchJournal;

    }

    private void OnDisable()
    {
        InputManager.Instance.OnRightClicked.action.performed -= NextPage;
        InputManager.Instance.OnLeftClicked.action.performed -= PreviousPage;

        InputManager.Instance.OnTABClicked.action.performed -= SwitchJournal;
    }

    private void Start()
    {
        HidePages();
    }
    void SwitchJournal(InputAction.CallbackContext context)
    {
        SwitchJournal(!journalOpen);
    }
   public void SwitchJournal(bool journalState)
    {
        journalOpen = journalState;
        if (journalOpen)
        {
            recipiesJournalSites[lastPageOpened].SetActive(true);
        }
        else
        {
            HidePages();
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
        if (pageSide == PageSide.Next)
        {
            lastPageOpened++;
            if(lastPageOpened > numOfLastPageUnlocked)
            {
                lastPageOpened = numOfLastPageUnlocked;
            }
            else
            {
                HidePages();
                recipiesJournalSites[lastPageOpened].SetActive(true);
            }
        }
        else
        {
             lastPageOpened--;
            if (lastPageOpened < 0)
            {
                lastPageOpened = 0;
            }
            else 
            {
                HidePages();
                recipiesJournalSites[lastPageOpened].SetActive(true);
            }
        }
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
    }
}
