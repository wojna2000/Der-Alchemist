using UnityEngine;

public class AntyAllergensSpawner : MonoBehaviour
{
    [SerializeField] GameObject AntyAllergenPrefab;

    [SerializeField] GameObject SpawnSpot;

    [SerializeField] GameObject ActivePill;

    public void SpawnPill()
    {
        ActivePill = Instantiate(AntyAllergenPrefab);
        ActivePill.transform.position = SpawnSpot.transform.position;
    }
}
