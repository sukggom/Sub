using System;
using System.Collections.Generic;
using UG.Framework;
using UnityEngine;


public enum eRedDotImageType
{
    eBase,
    eUpgrade,
}
public enum eRedDotCheckGroup
{
    Inventory,
    Story,
    Dispatch,
    Mail,
    Attend,
    Task,
    Shop
}

public enum eRedDotdCheckValue
{
    Inventory_Main = eRedDotCheckGroup.Inventory << 8,
    Invectory_Compose,
    Inventory_AutoCompose,
    Inventory_CharacterLevelUp,

    Story_Main = eRedDotCheckGroup.Story << 8,

    DispatchSideMenu = eRedDotCheckGroup.Dispatch << 8,
    DispatchSlot,
    DispatchLobbyMenu,

    MailSideMenu = eRedDotCheckGroup.Mail << 8,

    AttendSideMenu = eRedDotCheckGroup.Attend <<8,

    TaskSideMenu = eRedDotCheckGroup.Task << 8,
    TaskDaily,
    TaskWeekly,
    TaskAchieve,

    Shop = eRedDotCheckGroup.Shop << 8,
}




public class RedDotManager : IStaticUnInitializer
{
    private static RedDotManager manager;
    public static RedDotManager Manager
    {
        get
        {
            if (null != manager)
            {
                return manager;
            }
            else
            {
                manager = new RedDotManager();
                manager.Initialize();
                UFramework.AddStaticManager(Manager);
                return manager;
            }
        }
    }

    public interface IChecker
    {
        void CheckForUpdate(UIRedDotBinder InBinder);
    }
    public interface IUITarget
    {
        RectTransform GetActivityTarget(eRedDotdCheckValue InValueType, out Vector2 OutOffset, out eRedDotImageType OutType);

        void AddRedDotObject(UIRedDot InRedDot);
    }

    //룰과 메시지는 같지만 체크하는 로직이 다를때 배열
    private List<IChecker[]> Checkers = new List<IChecker[]>();
    private List<UIRedDotBinder> Binders = new List<UIRedDotBinder>();

    private void Initialize()
    {
        Checkers.FillNull(EnumHelper.RedDotGroupMax);

        Checkers[(int)eRedDotCheckGroup.Inventory] = new IChecker[]
        {
            new UIRedDotChecker_Compose(),
            new UIRedDotChecker_EquipSlot(),
            new UIRedDotChecker_Character()
        };
        Checkers[(int)eRedDotCheckGroup.Story] = new IChecker[]
        {
            new UIRedDotChecker_Story()
        };

        Checkers[(int)eRedDotCheckGroup.Dispatch] = new IChecker[]
        {
            new UIRedDotChecker_Dispatch()
        };

        Checkers[(int)eRedDotCheckGroup.Mail] = new IChecker[]
        {
            new UIRedDotChecker_Mail()
        };

        Checkers[(int)eRedDotCheckGroup.Attend] = new IChecker[]
        {
            new UIRedDotChecker_Attend()
        };

        Checkers[(int)eRedDotCheckGroup.Task] = new IChecker[]
        {
            new UIRedDotChecker_Task()
        };

        Checkers[(int)eRedDotCheckGroup.Shop] = new IChecker[]
        {
            new UIRedDotChecker_PremiumShopPackage()
        };

        Binders.FillNew(EnumHelper.RedDotGroupMax);
    }

    public void PreUnInitialize()
    {
        Checkers.Clear();

        for (int i = 0; i < Binders.Count; ++i)
        {
            Binders[i].UnInitailize();
        }

        Binders.Clear();
    }


    public void UnInitialized()
    {
        manager = null;
    }

    public void RegistUI(eRedDotdCheckValue InType, IUITarget InTarget)
    {
        UIRedDotBinder Binder = Binders[toGroup(InType)];
        if (null == Binder)
        {
            ULogger.Error($"Regist failed. Invalid group. Type: {InType}");

            return;
        }

        Binder.AddTarget(InType, InTarget);
    }

    public bool IsActiveType(eRedDotdCheckValue InType, RedDotManager.IUITarget InTarget)
    {
        UIRedDotBinder Binder = Binders[toGroup(InType)];
        if (null == Binder)
        {
            return false;
        }

        return Binder.IsActiveType(InType, InTarget);
    }

    public void UnRegistUI(eRedDotdCheckValue InType, IUITarget InTarget)
    {
        if (Binders.Count > 0)
        {
            UIRedDotBinder Binder = Binders[toGroup(InType)];
            if (null == Binder)
            {
                ULogger.Error($"Regist failed. Invalid group. Type: {InType}");

                return;
            }

            //Binder.PreUpdate();

            Binder.RemoveTarget(InType, InTarget);
        }
    }

    public void CheckForUpdateAll()
    {
        for (int i = 0; i < Checkers.Count; ++i)
        {
            CheckForUpdate((eRedDotCheckGroup)i);
        }
    }

    public void CheckForUpdate(eRedDotCheckGroup InGroup)
    {
        if(Binders == null || Binders.Count <= 0)
        {
            return;
        }

        UIRedDotBinder Binder = Binders[(int)InGroup];
        if (null == Binder)
        {
            ULogger.Error($"CheckForUpdate Error. Null Binder. Group: {InGroup}");

            return;
        }

        Binder.PreUpdate();

        if (Binder.GetTargetCount() > 0)
        {
            IChecker[] Checker = Checkers.SafeGet((int)InGroup);
            if (null == Checker)
            {
                ULogger.Error($"CheckForUpdate Error. Null Checker. Group: {InGroup}");
            }
            else
            {
                for (int i = 0; i < Checker.Length; ++i)
                {
                    Checker[i].CheckForUpdate(Binder);
                }
            }
        }

        Binder.LateUpdate();
    }

    private int toGroup(eRedDotdCheckValue InType)
    {
        return ((int)InType) >> 8;
    }

    public void ChangingScene()
    {
    }
}