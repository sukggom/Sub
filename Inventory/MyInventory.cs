using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UG.Framework;

public interface IInventoryReference
{
    public BaseItem GetItem(int InItemIndex);
    public BaseItem GetItem(long InID);
    public List<BaseItem> GetItemList();
}


public abstract class BaseInventory
{
    protected IInventoryReference InventoryReference = null;
    public virtual void Initialize(IInventoryReference InRef)
    {
        InventoryReference = InRef;
    }

    public virtual void UnInitialize()
    {
        ClearData();
        InventoryReference = null;
    }

    public virtual void ClearData()
    {

    }


    protected BaseItem GetItem(int InItemIndex)
    {
        return InventoryReference.GetItem(InItemIndex);
    }
    protected BaseItem GetItem(long InID)
    {
        return InventoryReference.GetItem(InID);
    }
    protected List<BaseItem> GetItemList()
    {
        return InventoryReference.GetItemList();
    }
}


public class MyInventory : IInventoryReference
{
    protected List<BaseItem> ItemList = new List<BaseItem>();

    public virtual void Initialize()
    {

    }

    public void ClearData()
    {
        for(int i =0; i < ItemList.Count; ++i)
        {
            ItemList[i].UnInitialize();
        }
        ItemList.Clear();
    }

    public BaseItem GetItem(int InItemIndex)
    {
        for (int i = 0; i < ItemList.Count; ++i)
        {
            if (ItemList[i].GetData().GetIndex() == InItemIndex)
            {
                return ItemList[i];
            }
        }

        return null;

    }

    public BaseItem GetItem(long InID)
    {
        for(int i =0; i < ItemList.Count; ++i)
        {
            if(ItemList[i].ID == InID)
            {
                return ItemList[i];
            }
        }

        return null;
    }

    public IEnumerator<IItemIcon> GetItemIcons()
    {
        for (int i = 0; i < ItemList.Count; ++i)
        {
            if (ItemList[i] is IItemIcon)
            {
                yield return ItemList[i] as IItemIcon;
            }
        }
    }

    public List<BaseItem> GetItemList()
    {
        return ItemList;
    }

    public void AddItem(BaseItem InItem)
    {
        for(int i =0; i <ItemList.Count; ++i)
        {
            if(InItem.ID == ItemList[i].ID)
            {
                //없어서 만들어졌는데 있다면 문제가있슴
                ULogger.Error("BaseInventory AddItem Id is Exist");
                return;
            }
        }

        ItemList.Add(InItem);
    }

    public void SetCount(long InID, int InCount)
    {
        var Item = GetItem(InID);
        if(Item != null)
        {
            Item.SetCount(InCount);
        }
    }

    public void RemoveItem(long InID)
    {
        for(int i = ItemList.Count - 1; i >= 0; i--)
        {
            if(InID == ItemList[i].ID)
            {
                if (ItemList[i].GetEquiped())
                {
                    PlayerManager.Manager.GetEquipableInventory(ItemList[i].GetInventoryType()).UnEquip(ItemList[i].ID);
                }

                ItemList[i].UnInitialize();
                ItemList.RemoveAt(i);
                return;
            }
        }
    }


    public virtual void UnInitialize()
    {
        for(int i =0; i < ItemList.Count; ++i)
        {
            ItemList[i].UnInitialize();
        }

        ItemList.Clear();
    }

}
