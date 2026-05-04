using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Base.Laboratory.Core.Abstracts.Properties;

public class Laba341 : MonoBehaviour
{
    private string sub1, sub2;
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
        if (other.gameObject.GetComponent<BaseSubstanceProperties>().Name.Contains("+")) {
            sub1 = other.gameObject.GetComponent<BaseSubstanceProperties>().Name;
        }else
        {
            sub2 = other.gameObject.GetComponent<BaseSubstanceProperties>().Name;
        }
        React(sub1,sub2);
    }
    public void React(string sub1,string sub2)
    {
        if (sub1 == "Ba2+"){

        }else if (sub1 == "Sr2+"){

        }else
        {

        }

    }
}
