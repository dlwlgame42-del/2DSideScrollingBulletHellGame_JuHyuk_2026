using UnityEngine;

public class ItemHeart : ItemBase
{
    protected override void ItemEffect(Collider2D collision)
    {
        collision.GetComponent<PlayerHP>().GetHeart();
    }
}
