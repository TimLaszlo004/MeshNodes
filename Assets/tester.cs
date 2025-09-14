using UnityEngine;
using System.Collections.Generic;
using MeshNodes;

public class tester : MonoBehaviour
{
    [SerializeField] NodeRenderer nodeRenderer;
    [SerializeField] float multiplier = 0.01f;

    public void slider(float value) {
        nodeRenderer.inputVariables[3].SetValue(new Vector3(value*multiplier, 0, 0));
    }
}
