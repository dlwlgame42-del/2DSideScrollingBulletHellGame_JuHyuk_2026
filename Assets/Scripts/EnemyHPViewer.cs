using UnityEngine;
using UnityEngine.UI;

public class EnemyHPViewer : MonoBehaviour
{
    private EnemyHP enemyHP;
    private Slider sliderHP;

    public void Setup(EnemyHP enemyHP)
    {
        this.enemyHP = enemyHP;
        sliderHP = GetComponent<Slider>();
    }

    private void Update()
    {
        sliderHP.value = enemyHP.CurrentHP / enemyHP.MaxHP;
    }
}