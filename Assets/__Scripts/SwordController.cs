using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class SwordController : MonoBehaviour
{
    private GameObject sword;
    private Dray dray;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Find the Sword child of the Sword Controller
        Transform swordT = transform.Find("Sword");
        if(swordT == null)
        {
            Debug.LogError("Could not find Sword child of SwordController");
            return;
        }

        sword = swordT.gameObject;

        //Find the Dray component on the parent of SwordController
        dray = GetComponentInParent<Dray>();
        if (dray == null)
        {
            Debug.LogError("Could not find parent component Dray");
            return;
        }

        //Deactivate the sword
        sword.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, 90 * dray.facing);
        sword.SetActive(dray.mode == Dray.eMode.attack);
    }
}
