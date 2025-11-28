using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public static GameOver instance;
    public GameObject GameOverPanel;
    private void Awake()
    {
        instance = this;
    }
    
}
