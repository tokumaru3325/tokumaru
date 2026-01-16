using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class BlendShapeController : MonoBehaviour
{
    [SerializeField] private SkinnedMeshRenderer smr;
    string[] targets = { "胸部アーマー", "リアユニット", "大腿下消", "レッグパーツ", "右SRGランチャー" };
    bool change = false;
    // Start is called before the first frame update
    void Start()
    {

    }
    void LateUpdate()
    {
        foreach (var name in targets)
        {
            int idx = smr.sharedMesh.GetBlendShapeIndex(name);
            if (idx >= 0)
                smr.SetBlendShapeWeight(idx, 100f);
            change = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
