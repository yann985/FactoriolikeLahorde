using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class S_SceneSwitcher : MonoBehaviour
{
    
    public string SceneName;

    
    public Button SwitchButton;

    private void Start()
    {
        if (SwitchButton != null)
            SwitchButton.onClick.AddListener(OnSwitchButtonClicked);
    }

    private void OnSwitchButtonClicked()
    {
        if (string.IsNullOrEmpty(SceneName))
        {
            Debug.LogWarning("Aucun nom de scène défini !");
            return;
        }

        SceneManager.LoadScene(SceneName);
    }
}
