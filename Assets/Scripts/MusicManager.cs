using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MusicManager : MonoBehaviour {
    public AudioSource audioSource;
    public AudioClip[] music;

    public TMP_Dropdown musicDropdown;
    public Slider volumeSlider;

    private float[] savedTime; // store time of each track

    void Start() {
        savedTime = new float[music.Length];

        volumeSlider.onValueChanged.AddListener(ChangeVolume);
        musicDropdown.onValueChanged.AddListener(ChangeTrack);

        audioSource.loop = true;
        ChangeTrack(0);
    }

    void Update() {
        // save playing time continuously
        if (audioSource.isPlaying) {
            int current = musicDropdown.value;
            savedTime[current] = audioSource.time;
        }
    }

    void ChangeTrack(int index) {
        // save current before switching
        int previous = musicDropdown.value;
        savedTime[previous] = audioSource.time;

        audioSource.clip = music[index];

        // if track ended, restart — else continue
        if (savedTime[index] < audioSource.clip.length)
            audioSource.time = savedTime[index];
        else
            savedTime[index] = 0f;

        audioSource.Play();
    }

    void ChangeVolume(float v) {
        audioSource.volume = v;
    }
}
