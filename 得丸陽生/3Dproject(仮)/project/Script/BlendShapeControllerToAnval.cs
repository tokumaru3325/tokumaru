using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlendShapeControllerToAnval : MonoBehaviour
{

    [SerializeField] private SkinnedMeshRenderer smr;
    string[] targets = {"LP4L","M4R", "M4R刃"};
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
