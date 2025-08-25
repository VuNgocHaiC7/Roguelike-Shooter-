public class MoneyCollectable : Collectable
{
    public override void Trigger()
    {
        Pref.coins += _bounus;
        GUIManager.Ins.UpdateCoinsCounting(Pref.coins);

        AudioController.Ins.PlaySound(AudioController.Ins.coinPickup);
    }
}
