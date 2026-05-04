using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Base.Laboratory.Core.Abstracts.Properties;
using Assets.Base.Laboratory.Core.Actions.BaseSubstanceActions;

public class Laboratory5 : MonoBehaviour
{
    private string tag1, tag2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!string.IsNullOrEmpty(tag1) && !string.IsNullOrEmpty(tag2))
        {
            BaseSolidActions.AppearObject(gameObject.GetComponent<BaseObjectProperties>().ChildObjects[0].gameObject);
            BaseSolidActions.AppearObject(gameObject.GetComponent<BaseObjectProperties>().ChildObjects[1].gameObject);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Mn2+")
        {
            tag1 = other.gameObject.tag;
        }
        if(other.gameObject.tag == "NaOH")
        {
            tag2 = other.gameObject.tag;
        }
    }
}
