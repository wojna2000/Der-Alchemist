using UnityEngine;

[CreateAssetMenu(fileName = "Allergy", menuName = "Scriptable Objects/Allergy")]
public class Allergy : ScriptableObject
{
    public AllergyName nameAllergy;
    public Ingredient crossIngredient;
    public RacesEnum race;

    [Range(1, 3)] public int antyAllergen;
}
