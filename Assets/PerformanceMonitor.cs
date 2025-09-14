using UnityEngine;
using System.Collections.Generic;

public class PerformanceMonitor : MonoBehaviour
{
    List<float> deltas = new List<float>();
    public string filename = "test.txt";

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        deltas.Add(Time.deltaTime);
    }

    public void clear() {
        deltas.Clear();
    }

    public void dump() {
#if UNITY_EDITOR
        using (System.IO.StreamWriter file = new System.IO.StreamWriter($"Assets/{filename}"))
        {
            foreach (float delta in deltas)
            {
                file.WriteLine(delta);
            }
        }
#else
        using (System.IO.StreamWriter file = new System.IO.StreamWriter(filename))
        {
            foreach (float delta in deltas)
            {
                file.WriteLine(delta);
            }
        }
#endif
    }
}
