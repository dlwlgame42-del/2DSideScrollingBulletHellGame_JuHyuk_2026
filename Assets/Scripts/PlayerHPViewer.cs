using UnityEngine;
using UnityEngine.UI;

public class PlayerHPViewer : MonoBehaviour
{
    private PlayerHP playerHP;
    private Slider sliderHP;

    public void Setup(PlayerHP playerHP)
    {
        this.playerHP = playerHP;
        sliderHP = GetComponent<Slider>();
    }

    private void Update()
    {
        sliderHP.value = playerHP.CurrentHP / playerHP.MaxHP;
    }
}
