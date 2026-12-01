using UnityEngine;
using Broccoli.Controller;

public class BroccoWindStarter : MonoBehaviour
{
    public BroccoTreeController_FJG_1_10_3[] trees;

    void Start()
    {
        foreach (var t in trees)
        {
            if (t == null) continue;

            // Tell the tree to use its own wind
            t.windInstance = BroccoTreeController_FJG_1_10_3.WindInstance.Local;

            // HERE YOU SET YOUR VALUES
            t.SetLocalCustomWind(
                windMain: 1.2f,              // tree sway strength
                windTurbulence: 0.7f,        // leaf flutter
                windDirection: new Vector3(1f, 0.1f, 0f) // wind direction
            );
        }
    }
}
