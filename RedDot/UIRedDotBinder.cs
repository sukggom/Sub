using System.Collections.Generic;
using UnityEngine;
using UG.Framework;

public interface IUINewActivityMarkDestroyer
{
    void DestroyRedDot(UIRedDot InMark);
}

public class UIRedDotBinder : IUINewActivityMarkDestroyer
{
    //패널이 여러개 일수가 있다...!?
    private Dictionary<eRedDotdCheckValue, List<RedDotManager.IUITarget>> Targets
        = new Dictionary<eRedDotdCheckValue, List<RedDotManager.IUITarget>>();

    private List<UIRedDot> Items = new List<UIRedDot>();

    private bool UnInitialized = false;

    void IUINewActivityMarkDestroyer.DestroyRedDot(UIRedDot InMark)
    {
        Items.Remove(InMark);
    }

    public void UnInitailize()
    {
        //RedDot 삭제는 ViewBehaviour가 해줌

        for(int i = Items.Count - 1; i >= 0; i--)
        {
            Items[i].CallDestroyer();
        }

        Items.Clear();

        Targets.Clear();

        UnInitialized = true;
    }

    public int GetTargetCount()
    {
        return Targets.Count;
    }

    public void AddTarget(eRedDotdCheckValue InType, RedDotManager.IUITarget InTarget)
    {
        List<RedDotManager.IUITarget> TargetList = null;
        if (false == Targets.TryGetValue(InType, out TargetList))
        {
            TargetList = new List<RedDotManager.IUITarget>();

            Targets.Add(InType, TargetList);
        }

        if (TargetList.Contains(InTarget))
        {
            ULogger.Error($"Contains Target!  {InType}  Target {InTarget.ToString()}");
        }
        else
        {
            TargetList.Add(InTarget);
        }
    }

    public bool IsActiveType(eRedDotdCheckValue InType, RedDotManager.IUITarget InTarget)
    {
        List<RedDotManager.IUITarget> TargetList = null;
        if (Targets.TryGetValue(InType, out TargetList) == true)
        {
            if (TargetList.Contains(InTarget))
                return true;
        }

        return false;
    }

    public void RemoveTarget(eRedDotdCheckValue InType, RedDotManager.IUITarget InTarget)
    {
        if (UnInitialized)
        {
            return;
        }

        List<RedDotManager.IUITarget> TargetList = null;
        if (false == Targets.TryGetValue(InType, out TargetList))
        {
            ULogger.Error($"Remove Target Failed. Type: {InType}");

            return;
        }

        if (TargetList.Contains(InTarget))
        {
            TargetList.Remove(InTarget);
        }
    }

    public void PreUpdate()
    {
        this.destroyAllItems();
    }


    public void Update(eRedDotdCheckValue InType)
    {
        List<RedDotManager.IUITarget> TargetList = null;
        if (false == Targets.TryGetValue(InType, out TargetList))
        {
            return;
        }

        for (int i = 0; i < TargetList.Count; ++i)
        {
            RedDotManager.IUITarget Target = TargetList[i];

            Vector2 Offset;
            eRedDotImageType OutImageType;
            RectTransform TargetTransform = Target.GetActivityTarget(InType, out Offset, out OutImageType);
            if (null == TargetTransform)
            {
#if UNITY_EDITOR
                ULogger.Log($"null Transform. Type: {InType}");
#endif

                continue;
            }

            string PrefabName = "";

            switch (OutImageType)
            {
                case eRedDotImageType.eUpgrade:
                    {
                        PrefabName = "UI/RedDot/UIUpgradeArrow.prefab";
                    }
                    break;

                default:
                    {
                        PrefabName = "UI/RedDot/UIRedDot.prefab";
                    }
                    break;
            }

            UIRedDot NewRedDot = UResources.Manager.AssetInstantiate<UIRedDot>(
                new UAssetID(PrefabName));


            NewRedDot.AttachParent(TargetTransform);
            NewRedDot.SetLocalScale(Vector3.one);
            NewRedDot.SetDestroyer(this);
            NewRedDot.SetLocalPosition(Offset);

#if UNITY_EDITOR
            NewRedDot.NewActivityType = InType;
#endif

            Items.Add(NewRedDot);
            Target.AddRedDotObject(NewRedDot);
        }
    }

    public void LateUpdate()
    {
    }

    private void destroyAllItems()
    {
        for (int i = 0; i < Items.Count; ++i)
        {
            if(null != Items[i])
            {
                Items[i].SetDestroyer(null);
                Items[i].DestroyGameObject();
            }
        }

        Items.Clear();
    }


}
