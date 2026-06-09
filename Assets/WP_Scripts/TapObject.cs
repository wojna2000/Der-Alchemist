using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class TapObject : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] GameObject firstBaseButton;
    [SerializeField] GameObject secondBaseButton;
    [SerializeField] GameObject thirdBaseButton;

    [Header("Colliders")]
    [SerializeField] GameObject firstSpot;
    [SerializeField] GameObject secondSpot;
    [SerializeField] GameObject thirdSpot;

    [Header("Particles Systems")]
    [SerializeField] ParticleSystem firstParticleSystem;
    [SerializeField] ParticleSystem secondParticleSystem;
    [SerializeField] ParticleSystem thirdParticleSystem;

    PotionObject CurrentPotion;

    public int buttonIndexGiven;
    public void OnTriggersActive(Collider2D collider, int index)
    {
        if (collider.GetComponent<PotionObject>() == null)
        {
            return;
        }
        {
            CurrentPotion = collider.GetComponent<PotionObject>();
        }
        if (index == 1)
        {
            firstBaseButton.SetActive(true);

        }
        else if(index == 2)
        {
            secondBaseButton.SetActive(true);
        }
        else if (index == 3)
        {
            thirdBaseButton.SetActive(true);
        }
    }
    public void OnTriggersDeactive(Collider2D collider, int index)
    {
       
        if (index == 1)
        {
            firstBaseButton.SetActive(false);

        }
        else if (index == 2)
        {
            secondBaseButton.SetActive(false);
        }
        else if (index == 3)
        {
            thirdBaseButton.SetActive(false);
        }

        
    }
    void Start()
    {
        firstBaseButton.SetActive(false);
        secondBaseButton.SetActive(false);
        thirdBaseButton.SetActive(false);
    }

    public void GiveButtonIndex(int index)
    {
        buttonIndexGiven = index;
    }
    public void FillBase(LiquidBase liquidBase)
    {
        
        StartCoroutine(FillBaseCourotine(liquidBase, buttonIndexGiven));
        
    }

   IEnumerator FillBaseCourotine(LiquidBase liquidBase, int index)
    {
        switch(index)
        {
            case 1:
                CurrentPotion.transform.position = firstSpot.transform.position;
                break;
            case 2:
                CurrentPotion.transform.position = secondSpot.transform.position;
                break;
            case 3:
                CurrentPotion.transform.position = thirdSpot.transform.position;
                break;

        }
        CurrentPotion.GetComponent<DragableItem>().enabled = false;
        switch (index)
        {
            case 1:
                firstParticleSystem.Play();
                
                break;
            case 2:
                secondParticleSystem.Play();
                break;
            case 3:
                thirdParticleSystem.Play();
                break;

        }
        yield return new WaitForSeconds(firstParticleSystem.main.duration);
        CurrentPotion.potionHandler.GiveBaseToPotion(liquidBase);
        CurrentPotion.activeSpriteIndex = 2;
        CurrentPotion.RefreshSprite();
        CurrentPotion.GetComponent<DragableItem>().enabled = true;

    }
    
}
