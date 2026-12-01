using UnityEngine;
using TMPro;

public class CharacterSelector : MonoBehaviour
{
    public GameObject bananaMan1;
    public GameObject bananaMan2;
    public TMP_Dropdown dropdown;

    void Start()
    {
        dropdown.onValueChanged.AddListener(OnCharacterChanged);
        OnCharacterChanged(dropdown.value);
    }

    void OnCharacterChanged(int index)
    {
        switch (index)
        {
            case 0: // Banana Man 1
                bananaMan1.SetActive(true);
                bananaMan2.SetActive(false);
                break;

            case 1: // Banana Man 2
                bananaMan1.SetActive(false);
                bananaMan2.SetActive(true);
                break;
        }
    }
}
