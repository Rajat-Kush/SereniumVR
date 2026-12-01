using TMPro;
using UnityEngine;

public class BreathingOrb : MonoBehaviour {
    public float inhaleTime = 4f;
    public float holdTime = 7f;
    public float exhaleTime = 8f;

    public float minScale = 0.8f;
    public float maxScale = 1.5f;

    [Header("Point Light")]
    public Light auraLight;
    public float minLight = 0.5f;
    public float maxLight = 5000f;

    [Header("UI")]
    public TextMeshProUGUI breathingText;

    public float bobSpeed = 0.6f;
    public float bobAmount = 0.05f;
    private Vector3 textOriginalPos;

    private Vector3 originalScale;
    private float timer;
    private enum BreathPhase { Inhale, Hold, Exhale }
    private BreathPhase phase = BreathPhase.Inhale;

    private void Start() {
        originalScale = transform.localScale;

        if (breathingText != null)
            textOriginalPos = breathingText.transform.localPosition;

        UpdateUI("INHALE");
    }

    private void Update() {
        timer += Time.deltaTime;

        if (breathingText != null) {
            float offset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            breathingText.transform.localPosition = textOriginalPos + new Vector3(0, offset, 0);
        }

        switch (phase) {
            case BreathPhase.Inhale:
                BreathingLerp(minScale, maxScale, minLight, maxLight, inhaleTime);

                if (timer >= inhaleTime) {
                    timer = 0f;
                    phase = BreathPhase.Hold;
                    UpdateUI("HOLD");
                }
                break;

            case BreathPhase.Hold:
                // Hold = no scale change. Keep max size.
                transform.localScale = originalScale * maxScale;
                if (auraLight != null) auraLight.intensity = maxLight;

                if (timer >= holdTime) {
                    timer = 0f;
                    phase = BreathPhase.Exhale;
                    UpdateUI("EXHALE");
                }
                break;

            case BreathPhase.Exhale:
                BreathingLerp(maxScale, minScale, maxLight, minLight, exhaleTime);

                if (timer >= exhaleTime) {
                    timer = 0f;
                    phase = BreathPhase.Inhale;
                    UpdateUI("INHALE");
                }
                break;
        }
    }

    void BreathingLerp(float startScale, float endScale, float startLight, float endLight, float duration) {
        float t = timer / duration;
        float eased = Mathf.SmoothStep(0, 1, t); // calm animation curve

        transform.localScale = originalScale * Mathf.Lerp(startScale, endScale, eased);

        if (auraLight != null)
            auraLight.intensity = Mathf.Lerp(startLight, endLight, eased);
    }

    void UpdateUI(string text) {
        if (breathingText != null)
            breathingText.text = text;
    }
}
