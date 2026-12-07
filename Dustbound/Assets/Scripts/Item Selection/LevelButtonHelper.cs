using UnityEngine;

public class LevelButtonHelper : MonoBehaviour
{
    public void SelectLevel(string levelSceneName)
    {
        GameManager.Instance.ChooseLevel(levelSceneName);
    }
}