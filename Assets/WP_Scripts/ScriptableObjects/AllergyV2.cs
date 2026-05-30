using UnityEngine;

[CreateAssetMenu(fileName = "AllergyV2", menuName = "Scriptable Objects/AllergyV2")]
public class AllergyV2 : ScriptableObject
{
    public string allergyName;
    public AllergyDataSet[] allergyData;
    [Range(1, 3)] public int antyAllergensIndex;

}
