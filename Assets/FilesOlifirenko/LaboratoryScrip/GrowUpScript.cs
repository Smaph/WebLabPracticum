using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowUpScript : MonoBehaviour
{
    public GameObject gm;
    // Start is called before the first frame update
    void Start()
    {
        
        gm.transform.localScale = new Vector3(gm.transform.localScale.x*5, gm.transform.localScale.y*5, gm.transform.localScale.z*5);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
