using UG.Framework;

public class UIRedDot : UManagedBehaviour
{
    private IUINewActivityMarkDestroyer Destroyer = null;

#if UNITY_EDITOR
    public eRedDotdCheckValue NewActivityType = (eRedDotdCheckValue)0;
#endif

    public override void UnInitialize()
    {
        CallDestroyer();

        base.UnInitialize();
    }

    public void SetDestroyer(IUINewActivityMarkDestroyer InDestroyer)
    {
        Destroyer = InDestroyer;
    }

    public void CallDestroyer()
    {
        SetLocalScale(UnityEngine.Vector3.one);
        Destroyer?.DestroyRedDot(this);
        Destroyer = null;
    }
}
