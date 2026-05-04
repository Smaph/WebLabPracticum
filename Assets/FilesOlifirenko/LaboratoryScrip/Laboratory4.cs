using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Base.Laboratory.Core.Actions.BaseSubstanceActions;
using Assets.Base.Laboratory.Core.Abstracts.Properties;

public class Laboratory4 : MonoBehaviour
{
    private string tag1, tag2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!string.IsNullOrEmpty(tag1) && !string.IsNullOrEmpty(tag2))
        {
            BaseSolidActions.AppearObject(gameObject.GetComponent<BaseObjectProperties>().ChildObjects[0].gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Na2CO3")
        {
            tag1= other.gameObject.tag;
        }
        if(other.gameObject.tag == "LiCl")
        {
            tag2 = other.gameObject.tag;
        }
    }
}
