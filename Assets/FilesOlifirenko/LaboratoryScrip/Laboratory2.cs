using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Base.Laboratory.Core.Abstracts.Properties;



public class Laboratory2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Reagent")
        {
            StartCoroutine(laba2(other));
        }
    }
    IEnumerator laba2( Collider other)
    {
        var myParticle =  other.gameObject.GetComponent<BaseObjectProperties>().ChildParticles[0];
        var mySludge = other.gameObject.GetComponent<BaseObjectProperties>().ChildObjects[0];

        myParticle.gameObject.SetActive(true);

        yield return new WaitForSeconds(4);

        mySludge.gameObject.SetActive(true);
        mySludge.transform.parent = null;
        mySludge.gameObject.GetComponent<Renderer>().material.color = mySludge.gameObject.GetComponent<BaseSubstanceProperties>().ForeColor;

        Destroy(other.gameObject);

    }
}
