using UnityEngine;

public class ItemPowerUp : ItemBase
{
    protected override void ItemEffect(Collider2D collision)
    {
        collision.GetComponent<PlayerHP>().GetPowerUp();
    }
}
