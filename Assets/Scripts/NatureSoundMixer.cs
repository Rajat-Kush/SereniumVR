using UnityEngine;
using UnityEngine.UI;

public class NatureSoundMixer : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource rainSource;
    public AudioSource windSource;
    public AudioSource birdSource;


    [Header("Sliders")]
    public Slider rainSlider;
    public Slider windSlider;
    public Slider birdSlider;

    void Start()
    {
        // Initialize volumes
        rainSource.volume = rainSlider.value;
        windSource.volume = windSlider.value;
        birdSource.volume = birdSlider.value;
        // Add listeners
        rainSlider.onValueChanged.AddListener(v => rainSource.volume = v);
        windSlider.onValueChanged.AddListener(v => windSource.volume = v);
        birdSlider.onValueChanged.AddListener(v => birdSource.volume = v);
    }
}
