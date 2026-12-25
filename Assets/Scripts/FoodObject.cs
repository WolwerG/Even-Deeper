using UnityEngine;

public class FoodObject : CellObject
{
    public int AmountGranted = 10;
    public override void PlayerEntered()
    {
        SFXManager.Instance?.Play(SFXType.FoodPickup);
        Destroy(gameObject);

        //increase Food
        GameManager.Instance.ChangeFood(AmountGranted);
    }
}
