using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollerbarManager : MonoBehaviour
{

    public Scrollbar verticalScrollbar;

    // 初期設定したい値（0～1）
    [Range(0f, 1f)]
    public float initialValue = 1f;

    [Range(0f, 1f)]
    public float initialSize = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        if (verticalScrollbar == null)
        {
            Debug.LogWarning("Vertical Scrollbar がアサインされていません");
            return;
        }

        // 値を設定
        verticalScrollbar.value = initialValue;
        verticalScrollbar.size = initialSize;

        // 有効／無効も操作可能
        verticalScrollbar.enabled = true;

        // もし ScrollRect があればスクロール位置を同期させる
        ScrollRect sr = verticalScrollbar.GetComponentInParent<ScrollRect>();
        if (sr != null)
        {
            // 垂直方向ならこのように
            sr.verticalNormalizedPosition = verticalScrollbar.value;
        }
    }

    // Update is called once per frame
    void Update()
    {
        verticalScrollbar.value = initialValue;
        verticalScrollbar.size = initialSize;
    }
}
