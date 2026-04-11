using Unity.VisualScripting;
using UnityEngine;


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
        
    }

    private void OnDisable()
    {
        
    }
    void SwitchJournal()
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

    

    void ChangePage(PageSide pageSide)
    {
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
