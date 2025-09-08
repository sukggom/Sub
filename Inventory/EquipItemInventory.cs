using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UG.Framework;
using ItemCode = Models.Item.ItemCode;


public class EquipItemInventory : BaseEquipInventory, SlotLevelDataProvider
{
    protected override void CreateSlot()
    {
        EquipListClear();

        ItemCode[] EquipItemList = null;
        using (var DataRecord = GameRecord.GetClientConfigRecord())
        {
            EquipItemList = DataRecord.GetValue().GetEquipItemSlotCodeList();

            if (null == EquipItemList)
            {
                ULogger.Error("ClientConfig EquipitemList is Null");
                return;
            }

        }

        using (var EquipSlotRecord = GameRecord.GetEquipSlotInfoRecord())
        {
            var SlotRecord = EquipSlotRecord.GetValue().GetData(Models.EquipSlot.EquipSlotType.GEAR);

            for (int i = 0; i < EquipItemList.Length; ++i)
            {
                ItemCode Code = EquipItemList[i];

                if (Enum.IsDefined(typeof(ItemCode), Code) == false)
                {
                    ULogger.Error($"EquipitemList Code is Invalid Index : {i}");
                    continue;
                }

                int MaxLevel = SlotRecord.MaxLevel;

                EquipList.Add((int)Code, new EquipSlot((int)Code, this, MaxLevel));
            }
        }
    }


    public override NextLevelRequirePayment GetCurrentLevelUpMaterialData(int InSlotIndex, int InCurrentLevel, out int MaterialIndex)
    {
        MaterialIndex = 0;
        NextLevelRequirePayment Datas = null;

        using (var DataTrunk = GameRecord.GetEquipSlotInfoRecord())
        {
            var Data = DataTrunk.GetValue().GetData(Models.EquipSlot.EquipSlotType.GEAR);

            if (Data != null)
            {
                var SlotInfo = Data.GetCurrentSlot(InSlotIndex);

                MaterialIndex = SlotInfo.DataRecord.GetUpgradeMaterialIndex();

                var LevelData = Data.GetCurrentLevelData(InCurrentLevel);

                if (LevelData != null)
                {
                    Datas = LevelData.GetNextLevelRequirePayments();
                }
            }
        }

        return Datas;
    }

    public override int GetCurrentMaximumLevelUp(int InSlotIndex, int InCurrentLevel)
    {
        var Inven =  PlayerManager.Manager.GetInventory();

        using (var DataTrunk = GameRecord.GetEquipSlotInfoRecord())
        {
            var Data = DataTrunk.GetValue().GetData(Models.EquipSlot.EquipSlotType.GEAR);

            if (Data != null)
            {
                var SlotInfo = Data.GetCurrentSlot(InSlotIndex);

                int MaterialIndex = SlotInfo.DataRecord.GetUpgradeMaterialIndex();

                var Item = Inven.GetItem(MaterialIndex);

                if(Item == null)
                {
                    return 0;
                }

                int CurrentMaterialIndexCount = Item.Count;
                long CurrentGoldCount = PlayerManager.Manager.GetGold();

                int CheckIndexCount = 0;
                long CheckGoldCount = 0;

                int Level = 0;

                int MaxCount = Data.LevelInfos.Length;

                for(int i = 0; i < MaxCount; ++i)
                {
                    var LevelInfo = Data.LevelInfos[i];

                    if(LevelInfo.GetLevel() < InCurrentLevel)
                    {
                        continue;
                    }

                    if(LevelInfo.GetNextLevelRequirePayments() == null ||
                        LevelInfo.GetNextLevelRequirePayments() == null)
                    {
                        break;
                    }

                    CheckIndexCount += LevelInfo.GetNextLevelRequirePayments().GetUpgradeMaterialCount();
                    CheckGoldCount += LevelInfo.GetNextLevelRequirePayments().GetGoldCount();


                    if(CheckIndexCount > CurrentMaterialIndexCount || 
                        CheckGoldCount > CurrentGoldCount)
                    {
                        break;
                    }

                    Level = LevelInfo.GetLevel() + 1;
                }

                return  Mathf.Min(Data.MaxLevel, Level);
            }

            return 0;
        }
    }

    public override StatusOption[] GetCurrentLevelStatusOptionData(int InRank, int InSlotIndex, int InCurrentLevel)
    {
        StatusOption[] Options = null;

        using (var DataTrunk = GameRecord.GetEquipItemSlotStatusConfigRecord())
        {
            var Data = DataTrunk.GetValue().GetData(InRank);

            if (null != Data)
            {
                var StatusOptions = Data.GetCurrentLevelOptions(InSlotIndex, InCurrentLevel);

                Options = StatusOptions;
            }
        }

        return Options;
    }

    public override Models.EquipSlot.Equip.Input CreateEquipData(ItemCode InCode, long InEquipValue)
    {
        Models.EquipSlot.Equip.Input InputData = new Models.EquipSlot.Equip.Input();

        InputData.SlotType = Models.EquipSlot.EquipSlotType.GEAR;
        InputData.SlotNo = (byte)InCode;
        InputData.EquipValue = InEquipValue;

        ULogger.Log($"Send EquipData SlotType: {InputData.SlotType}, SlotNo : {InputData.SlotNo} , EquipValue : {InEquipValue}");

        return InputData;

    }

    public override string GetEquipSlotTypeName(int InSlotIndex)
    {
        return ULocalize.Manager.GetString(eLangCategory.UI, $"EquipItemSlotTypeName_{InSlotIndex}");

    }
}
