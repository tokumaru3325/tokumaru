using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;
using Photon.Realtime;
using System.Xml;
using UnityEngine.UIElements;
using TMPro;

public class TextChangeToButton : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI buttonText = null;
    // Start is called before the first frame update
    void Start()
    {
        if(buttonText != null)
        {
            buttonText.text = gameObject.name;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
