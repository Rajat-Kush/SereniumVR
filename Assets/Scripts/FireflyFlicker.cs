using UnityEngine;

public class FireflyFlicker : MonoBehaviour {
    private ParticleSystem ps;
    private ParticleSystem.MainModule main;

    void Start() {
        ps = GetComponent<ParticleSystem>();
        main = ps.main;
    }

    void Update() {
        float flicker = Mathf.PerlinNoise(Time.time * 2f, 0);
        Color c = main.startColor.color;
        c.a = Mathf.Lerp(0.2f, 1f, flicker);
        main.startColor = c;
    }
}
