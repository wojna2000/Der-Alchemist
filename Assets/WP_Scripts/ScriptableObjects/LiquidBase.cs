using UnityEngine;

[CreateAssetMenu(fileName = "LiquidBase", menuName = "Scriptable Objects/LiquidBase")]
public class LiquidBase : ScriptableObject
{
    public string baseName;
    public TextAsset baseDescription;

    public RacesEnum[] goodForRaces;
    public bool thirdBase;

    [SerializeField, TextArea(3, 10)] string designNotes;
}
