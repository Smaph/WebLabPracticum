using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Base.Laboratory.Core.Actions.BaseSubstanceActions;
using Assets.Base.Laboratory.Core.Abstracts.Properties;

public class Laboraory1 : MonoBehaviour
{
    private Vector3 point;
    private float movementTime;
    private GameObject gm;
 
    // Start is called before the first frame update
    void Start()
    {
        movementTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (gm != null)
        {
            if (Time.time > movementTime)
            {
                MoveForSeconds(0.5f);
                point = BaseSolidActions.GetRandTargetVector(gm,gameObject.GetComponentInParent<Transform>().position);
            }

             BaseSolidActions.DecreaseSolid(gm);
             BaseSolidActions.RandomMoveObject(gm, point);
             BaseColorActions.ChangeColor(gameObject, gameObject.GetComponent<BaseSubstanceProperties>().ForeColor, gameObject.GetComponent<BaseSubstanceProperties>().SpeedOfColoring);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Laba1")
        {
            if (other.gameObject.name == "Mg" && gameObject.tag == "cold")
            {
                gm = null;
            }
            else
            {
                gm = other.gameObject;
            }
        }

    }

    void MoveForSeconds(float seconds)
    {
        movementTime = Time.time + seconds;
    }
}
