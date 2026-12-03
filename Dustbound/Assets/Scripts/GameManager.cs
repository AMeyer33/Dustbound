using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string selectedLevel;
    public string selectedItem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SelectLevel(string level)
    {
        selectedLevel = level;
        SceneManager.LoadScene("ItemSelect");
    }

    /*public void SelectItem(string item)
    {
        selectedItem = item;

        SceneManager.LoadScene(selectedLevel);
    }
    */

    public void SelectItem(string item)
    {
        selectedItem = item;

        Debug.Log("Item selected: " + selectedItem);
        Debug.Log("Level selected: " + selectedLevel);

        SceneManager.LoadScene(selectedLevel);
    }
}
