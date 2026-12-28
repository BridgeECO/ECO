public class LifeRecoveryObject : SpecialObjectBase
{
    private const int AMOUNT_RECOVERY = 30;

    protected override void Interact()
    {
        base.Interact();
        if (SoundManager.HasInstance)
        {
            SoundManager.Instance.PlayWorldSfx(ESfxClip.SE_SO_HealingObject, transform);
        }
        LifeManager.Instance.Recover(AMOUNT_RECOVERY);
        SetState(false);
    }

    protected override void SetState(bool isOn)
    {
        gameObject.SetActive(isOn);
    }

    public override void ResetState()
    {
        base.ResetState();
        gameObject.SetActive(true);
    }
}
