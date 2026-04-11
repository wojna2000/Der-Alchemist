using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public enum PageSide
{
    Next, Previous
}
public class JournalManager : MonoBehaviour
{
   [SerializeField] GameObject[] journalSites;
   [SerializeField] int numOfLastPageUnlocked;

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

        nputManager.Instance.OnTABClicked.action.performed -= SwitchJournal;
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
            
        }
        else
        {
            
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
            
            }
        }
    }
}
