using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class AttachHPToUI : MonoBehaviour
{

    [SerializeField] private Slider hpSlider;           // スライダーの参照

    private PlayerStats stats;     // HPを持つキャラクター

    // Start is called before the first frame update
    void Start()
    {
        stats = GetComponentInParent<PlayerStats>();

        if (hpSlider != null && stats != null)
        {
            hpSlider.maxValue = stats.health;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hpSlider != null && stats != null)
        {
            hpSlider.value = stats.currentHealth; // HPを反映
        }
    }
}
