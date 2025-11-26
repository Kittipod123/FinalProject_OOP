using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class UiConTroller : MonoBehaviour
{

    public Slider healthBarSlider;
    public Player player; 

    private void Start()
    {
        healthBarSlider.maxValue = player.PlayerMaxHealth;
        healthBarSlider.value = player.PlayerHealth;

    }

    private void Update()
    {
        healthBarSlider.maxValue = player.PlayerMaxHealth;
        healthBarSlider.value = player.PlayerHealth;

    }



}
