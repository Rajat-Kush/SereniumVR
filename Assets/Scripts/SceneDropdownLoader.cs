using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneDropdownLoader : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    private bool ignoreFirstChange = true;

    void Start()
    {
        dropdown.onValueChanged.AddListener(OnSceneSelected);
    }

    void OnSceneSelected(int index)
    {
        // Prevent reload when UI reappears after scene load
        if (ignoreFirstChange)
        {
            ignoreFirstChange = false;
            return;
        }

        if (index == 0)
            SceneManager.LoadScene("Day");
        else
            SceneManager.LoadScene("Night");
    }
}
