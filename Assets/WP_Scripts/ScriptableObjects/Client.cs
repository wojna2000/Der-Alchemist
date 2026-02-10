using UnityEngine;

[CreateAssetMenu(fileName = "Client", menuName = "Scriptable Objects/Client")]
public class Client : ScriptableObject
{
    public string clientName;
    [SerializeField] string designeNotes;

    public Sprite basicClientSprite;
    public Sprite sadClientSprite;

    public Symptom[] clientSymptom;

    public void CureCheck()
    {

    }

}
