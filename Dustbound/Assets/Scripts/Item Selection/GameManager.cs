using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Saved Player Choices")]
    public string selectedLevel;
    public string selectedItem;

    private void Awake()
    {
        // Keep only one GameManager alive across all scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Called by Level Select buttons
    public void ChooseLevel(string levelSceneName)
    {
        selectedLevel = levelSceneName;
        SceneManager.LoadScene("ItemSelect"); // Change "ItemSelect" to your exact item scene name
    }

    // Called by Item Select buttons
    public void ChooseItemAndLoadLevel(string itemName)
    {
        selectedItem = itemName;
        SceneManager.LoadScene(selectedLevel);
    }
}