using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using Assets.Base.Laboratory.Core.Abstracts.Properties;

public class BernerFire : MonoBehaviour
{
    [ColorUsage(true, true)]
    private Gradient startColor;
    // Start is called before the first frame update
    void Start()
    {
        
        startColor = GetComponent<VisualEffect>().GetGradient("СolorOfFlame");
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(GetComponent<VisualEffect>().HasGradient("СolorOfFlame"));

        GetComponent<VisualEffect>().SetGradient("СolorOfFlame", other.gameObject.GetComponent<BaseSubstanceProperties>().GardColor);
    }

    private void OnTriggerExit(Collider other)
    {
        GetComponent<VisualEffect>().SetGradient("СolorOfFlame", startColor);

    }

}
