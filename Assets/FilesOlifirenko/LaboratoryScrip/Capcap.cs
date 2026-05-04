using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Base.Laboratory.Core.Abstracts.Properties;

public class Capcap : MonoBehaviour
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

        var a = other.gameObject.GetComponent<BaseObjectProperties>().ChildParticles[0];
        a.gameObject.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        var a = other.gameObject.GetComponent<BaseObjectProperties>().ChildParticles[0];
        a.gameObject.SetActive(false);
    }
}
