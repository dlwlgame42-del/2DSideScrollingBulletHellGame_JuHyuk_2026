using UnityEngine;

public class ItemStar : ItemBase
{
    protected override void ItemEffect(Collider2D collision)
    {
        collision.GetComponent<PlayerHP>().GetStar();
    }
}
