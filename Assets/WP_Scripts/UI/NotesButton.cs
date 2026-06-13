using UnityEngine;

public class NotesButton : MonoBehaviour
{
    GameObject notesPageObject;

    private void OnDisable()
    {
        notesPageObject.SetActive(false);
    }

    public void GiveNotesPage(GameObject newNotesPage)
    {
        notesPageObject = newNotesPage;
    }
}
