using UnityEngine;
using UnityEngine.UI;

public class TextScorce : MonoBehaviour
{

    public static TextScorce Instance;
    public void Awake()
    {
        Instance = this;
    }

    public Text scorceText;
    public Player player;
    void Start()
    {
        scorceText.text = player.score .ToString ()+"POINTS";
    }

    // Update is called once per frame
   public void AddPoint()
    {
        scorceText.text = player.score.ToString() + "POINTS";

    }
}
