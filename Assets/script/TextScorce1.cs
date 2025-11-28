using UnityEngine;
using UnityEngine.UI;

public class TextScorce1 : MonoBehaviour
{

    public static TextScorce1 Instance;
    public void Awake()
    {
        Instance = this;
    }

    public Text scorceText;
    public Player player;
    void Start()
    {
        scorceText.text = "Congerat U get point:" + player.score.ToString();
    }


}
