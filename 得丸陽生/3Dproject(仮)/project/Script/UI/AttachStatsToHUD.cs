using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttachStatsToHUD : MonoBehaviour
{

    [SerializeField] private Slider hpSlider;           // スライダーの参照
    [SerializeField] private Slider boostSlider;

    private PlayerStats stats;     // HPを持つキャラクターステート

    // Start is called before the first frame update
    void Start()
    {
        stats = GetComponentInParent<PlayerStats>();

        if (hpSlider != null && stats != null)
        {
            hpSlider.maxValue = stats.health;
            boostSlider.maxValue = stats.boost;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (hpSlider != null && stats != null)
        {
            hpSlider.value = stats.currentHealth; // HPを反映
            boostSlider.value = stats.currentBoost; //　ブーストを反映
        }
    }
}
