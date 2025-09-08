using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace UG.Framework
{
    public enum eTimeStaticKey : int
    {
        NetworkSyncKey = 1,
        Ranking = 2,
        MailRefresh = 3,

        DailyShop = 501,

        RewardedAd = 900,
        Max = 1000,
    }


    public interface ITimeManageReceiver : IMediatorDestination<int>
    {
        new void OnMessage(IMediatorSource InSender, int InKey);
    }


    public enum eSendEventType
    {
        eNone       = 0,
        eLobby      = 1,
        eGame       = 1 << 1,
        eAll        = ~0,
    }


    public interface ICheckTime
    {
        public bool CheckTime(long InTick);

        public int GetKey();

        bool CheckEventType(eSendEventType InEventType);
    }


    public class URemainTimeData : ICheckTime
    {
        public int Key;

        public long RemainTick;

        public eSendEventType SendEventType = eSendEventType.eAll;

        public URemainTimeData(eTimeStaticKey InStaticKey, float InRemainSec, eSendEventType InEventType = eSendEventType.eAll)
        {
            RemainTick = UDateTime.GetCurrentTime().AddSeconds(InRemainSec).Ticks;
            Key = (int)InStaticKey;
            SendEventType = InEventType;
        }
        public URemainTimeData(eTimeStaticKey InStaticKey, DateTime InEndTime, eSendEventType InEventType = eSendEventType.eAll)
        {
            RemainTick = InEndTime.Ticks;
            Key = (int)InStaticKey;
            SendEventType = InEventType;
        }

        public URemainTimeData(float InRemainSec, eSendEventType InEventType = eSendEventType.eAll)
        {
            RemainTick = UDateTime.GetCurrentTime().AddSeconds(InRemainSec).Ticks;
            Key = UTimeManager.GenerateKey;
            SendEventType = InEventType;
        }

        public URemainTimeData(DateTime InEndTime, eSendEventType InEventType = eSendEventType.eAll)
        {
            RemainTick = InEndTime.Ticks;
            Key = UTimeManager.GenerateKey;
            SendEventType = InEventType;
        }

        public void ResetTime(long InRemainSec)
        {
            RemainTick = UDateTime.GetCurrentTime().AddSeconds(InRemainSec).Ticks;
        }

        public bool CheckEventType(eSendEventType InEventType)
        {
            return (SendEventType & InEventType) > 0;
        }

        public bool CheckTime(long InTick)
        {
            return RemainTick <= InTick;
        }

        public int GetKey()
        {
            return Key;
        }
    }

    public class UTimeManager : UManager<UTimeManager> , IMediatorSource
    {
        private static int generateKey = 1001;
        private eSendEventType CurrentEventType = eSendEventType.eAll;

        public static int GenerateKey
        {
            get
            {
                if(generateKey >= int.MaxValue)
                {
                    generateKey = 1001;
                }
                return generateKey++;
            }
        }


        private List<ICheckTime> CheckList = new List<ICheckTime>();


        public override void ChangedScene()
        {
        }

        public override void ChangingScene()
        {
        }

        public override void Initialize()
        {
        }

        public override void UnInitialize()
        {
            CheckList.Clear();
        }

        public void SetEventType(eSendEventType InEventType)
        {
            CurrentEventType = InEventType;
        } 

        public void AddTimeEvent(ICheckTime InData)
        {
            ModifyTimeEvent(InData);

            ULogger.Log($"AddTimeEvent {InData.GetKey()}");
        }

        public bool IsContainKey(eTimeStaticKey InKey)
        {
            return IsContainKey((int)InKey);
        }

        public bool IsContainKey(int InKey)
        {
            foreach(var Data in CheckList)
            {
                if(Data.GetKey() == InKey)
                {
                    return true;
                }
            }
            return false;
        }

        private void ModifyTimeEvent(ICheckTime InData)
        {
            for(int i =0; i < CheckList.Count; ++i)
            {
                if(CheckList[i].GetKey() == InData.GetKey())
                {
                    CheckList[i] = InData;
                    return;
                }
            }

            CheckList.Add(InData);
        }

        public void RemoveTimeEvent(int Key)
        {
            int Count = CheckList.Count;

            for(int i = Count -1; i >= 0; i--)
            {
                if (CheckList[i].GetKey() == Key)
                {
                    CheckList.RemoveAt(i);
                    return;
                }
            }
        }

        public override void Update(float InDeltaTime)
        {
            for(int i = CheckList.Count - 1; i >= 0; i--)
            {
                if (CheckList[i].CheckEventType(CurrentEventType))
                {
                    if (CheckList[i].CheckTime(UDateTime.GetCurrentTime().Ticks))
                    {
                        SendEvent(CheckList[i].GetKey());
                        CheckList.RemoveAt(i);
                    }
                }
            }
        }

        public void SendEvent(int InKey)
        {
            UFramework.GetMediator().SendEvent(this, InKey);
        }

        public Type GetDestinationType()
        {
            return typeof(ITimeManageReceiver);
        }
    }


}
