using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UG.Framework;

public class RuneItemInventory : BaseEquipInventory , SlotLevelDataProvider
{
    public override StatusOption[] GetCurrentLevelStatusOptionData(int InRank, int InSlotIndex, int InCurrentLevel)
    {
        throw new NotImplementedException();
    }

    public override NextLevelRequirePayment GetCurrentLevelUpMaterialData(int InSlotIndex, int InCurrentLevel, out int MaterialIndex)
    {
        MaterialIndex = 0;
        NextLevelRequirePayment Datas = null;

        //using (var DataTrunk = GameRecord.GetRuneSlotRecord())
        //{
        //    var Data = DataTrunk.GetValue();

        //    if (Data != null)
        //    {
        //        var LevelData = Data.GetCurrentLevelData(InCurrentLevel);

        //        if (LevelData != null)
        //        {
        //            Datas = LevelData.NextLevelMaterialData;
        //        }
        //    }
        //}

        return Datas;
    }

    protected override void CreateSlot()
    {
        //for (int i = 0; i < EnumHelper.RunePlaceMax; ++i)
        //{
        //    if (Enum.IsDefined(typeof(eRuneType), (eRuneType)i))
        //    {
        //        if ((eRuneType)i == eRuneType.None)
        //        {
        //            continue;
        //        }

        //        EquipList.Add(i, new EquipSlot(i, this));
        //    }
        //}
    }

    public override Models.EquipSlot.Equip.Input CreateEquipData(Models.Item.ItemCode InCode, long InEquipValue)
    {
        Models.EquipSlot.Equip.Input InputData = new Models.EquipSlot.Equip.Input();

        InputData.SlotType = Models.EquipSlot.EquipSlotType.RUNE;
        InputData.SlotNo = (byte)InCode;
        InputData.EquipValue = InEquipValue;

        return InputData;

    }

    public override string GetEquipSlotTypeName(int InSlotIndex)
    {
        return ULocalize.Manager.GetString(eLangCategory.UI, $"RuneSlotTypeName_{InSlotIndex}");
    }

    public override int GetCurrentMaximumLevelUp(int InSlotIndex, int InCurrentLevel)
    {
        return 0;
    }
}
