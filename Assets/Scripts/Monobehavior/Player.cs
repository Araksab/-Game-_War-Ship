using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : Character
{
    public int coin_quantity=0;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("CanBePickUp"))
        {
            Item hitObject = other.gameObject.GetComponent<Consumable>().item;
            if(hitObject != null)
            {
                Debug.Log("Object : " + hitObject.objectName);
                switch(hitObject.itemType)
                {
                    case Item.ItemType.COIN:
                        coin_quantity += hitObject.quantity;
                        Debug.Log("Coin : " + coin_quantity);
                        break;
                    case Item.ItemType.HEALTH:
                        health = health + hitObject.quantity;
                        Debug.Log("Health : " + health);
                        break;
                    default:
                        break;
                }
            }
            
            other.gameObject.SetActive(false);
            

        }
        
    }

}
