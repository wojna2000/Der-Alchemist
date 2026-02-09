using System;
using UnityEngine;

public class ClientScript : MonoBehaviour
{
    public static Action ClientCured;
    public static Action ClientFailed;
    public static Action ClientHalfCured;

    public enum ReasonsOfCureFails
    {
        WrongIngredient = 1,
        Poison = 2,
        Allergy = 3
    }
    
}
