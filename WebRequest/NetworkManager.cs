using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Models.Shop;
using Models.Auth;
using System.Globalization;
using Newtonsoft;
using UG.Framework;
using System;
using System.Linq;
using Newtonsoft.Json.Serialization;


public interface IDynamicCheckReceiver
{
    public System.DateTime GetNextDateTime();
}

public static class Applications
{
    public static void Quit()
    {
        ULogger.Warning("App Quit.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public static void Restart()
    {
        ULogger.Warning("App Restart.");
        UScene.Manager.LoadScene("Reset", new UILoadingProgress(), null);
    }
}

class UNetworkWebBeahaviour : MonoBehaviour
{
    private string CurrentUrl;

    //public void Post<OutPutT>(
    //    string InJson, 
    //    System.Action<string> InCallBack , 
    //    System.Action<string> InErrorCallBack) 
    //    where OutPutT : Models.BaseOutput
    //{
    //    StartCoroutine(post(InJson, InCallBack, InErrorCallBack));
    //}

    public string GetServerUrl()
    {
        return CurrentUrl;
    }

    public void SetServerUrl(string InUrl)
    {
        ULogger.Log(InUrl);
        CurrentUrl = InUrl;
    }

    public IEnumerator Post<OutPutT>(
        string InUrl,
        string InJson,
        System.Action<OutPutT> InCallBack,
        System.Action<long> InErrorCallBack)
        where OutPutT : Models.ErrorCode.BaseOutput
    {
        using (UnityWebRequest Request = new UnityWebRequest(CurrentUrl + InUrl, "POST"))
        {
            byte[] body = new System.Text.UTF8Encoding().GetBytes(InJson);
            Request.uploadHandler = new UploadHandlerRaw(body);
            Request.downloadHandler = new DownloadHandlerBuffer();
            Request.SetRequestHeader("Content-Type", "application/json");


            ULogger.Log($"ApiKey {NetworkManager.Manager.ApiKey}");

            if (string.IsNullOrEmpty(NetworkManager.Manager.ApiKey) == false)
            {
                Request.SetRequestHeader("x-api-key", NetworkManager.Manager.ApiKey);
            }

            ULogger.Log("Request.SendWebRequest()");

            Request.timeout = 30;

            yield return Request.SendWebRequest();

            switch (Request.result)
            {
                case UnityWebRequest.Result.Success:
                    {
                        ULogger.Log($"Post Success! : {Request.downloadHandler.text}");

                        var settings = new Newtonsoft.Json.JsonSerializerSettings
                        {
                            TypeNameHandling = Newtonsoft.Json.TypeNameHandling.All,
                            SerializationBinder = NetworkManager.Manager.JsonDeserializeNameSpaceConverter
                        };

                        OutPutT Result = Newtonsoft.Json.JsonConvert.DeserializeObject<OutPutT>(Request.downloadHandler.text, settings);

                        InCallBack?.Invoke(Result);
                    }
                    break;

                default:
                    {
                        ULogger.Error($"UnityWebRequest Fail [Result]-{Request.result} : [error] : {Request.error}");

                        InErrorCallBack?.Invoke(Request.responseCode);
                    }
                    break;

            }

            //if (Request.responseCode == 200)
            //{
            //    ULogger.Log($"Post Success! : {Request.downloadHandler.text}");

            //    OutPutT Result = Newtonsoft.Json.JsonConvert.DeserializeObject<OutPutT>(Request.downloadHandler.text);

            //    InCallBack?.Invoke(Result);
            //}
            //else
            //{
            //    ULogger.Error($"UnityWebRequest Fail {Request.error}");

            //    InErrorCallBack?.Invoke(Request.responseCode);
            //}
        }
    }
}

public class NetworkManager : ITimeManageReceiver
{
    private static NetworkManager manager;
    public static NetworkManager Manager
    {
        get
        {
            if (null != manager)
            {
                return manager;
            }
            else
            {
                manager = new NetworkManager();
                manager.Initialize();
                return manager;
            }
        }
    }

    public string ApiKey { private set; get; } = string.Empty;
    public string CdnUrl { private set; get; } = string.Empty;
    public string CdnVersion { private set; get; } = string.Empty;
    public string UUID { private set; get; } = string.Empty;

    public UJsonDeserializeNameSpaceConverter JsonDeserializeNameSpaceConverter = null;
    private GameObject WebObject;
    private UNetworkWebBeahaviour WebBehaviour;

    private float UpdateTime = 600f;

    private List<IDynamicCheckReceiver> CheckList = new List<IDynamicCheckReceiver>();

    public System.DateTime LastUpdate_ServerSyncTime { private set; get; } = System.DateTime.MaxValue;

    public void LogOut()
    {
        ApiKey = string.Empty;
    }

    public void SetUUID(string InUUID)
    {
        UUID = InUUID;
    }

    public void SetServerUrl(string InUrl)
    {
        WebBehaviour.SetServerUrl(InUrl);
    }

    public void SetCdnUrl(string InUrl)
    {
        ULogger.Log(InUrl);
        CdnUrl = InUrl;

        if (!string.IsNullOrEmpty(CdnUrl))
        {
            string url = InUrl;
            string prefix = "Android_";

            int index = url.IndexOf(prefix);
            if (index != -1)
            {
                CdnVersion = url.Substring(index + prefix.Length);
            }
        }
    }

    public void Initialize()
    {
        WebObject = new GameObject("Network Object");
        WebBehaviour = WebObject.AddComponent<UNetworkWebBeahaviour>();
        GameObject.DontDestroyOnLoad(WebObject);
        Init_ModuleJosnConvert();


        UFramework.GetMediator().AddDestination(this);
    }

    private void Init_ModuleJosnConvert()
    {
        JsonDeserializeNameSpaceConverter = new UJsonDeserializeNameSpaceConverter();

        JsonDeserializeNameSpaceConverter.KnownTypes = new List<Type>
        {
            typeof(HDefaultShopCashBuyConfirmResultData),
            typeof(HEventPassShopCashBuyConfirmResultData),

            typeof(HEventPassShopBuyResultData),
            typeof(HDefaultShopBuyResultData),
            typeof(HBoxShopGachaBuyResultData),
        };
    }

    public void UnInitialize()
    {
        CheckList.Clear();

        if (null != WebObject)
        {
            GameObject.Destroy(WebObject);
            WebObject = null;
            WebBehaviour = null;
            manager = null;
        }

        UFramework.GetMediator().RemoveDestination(this);
    }

    public void SetApiKey(string InKey)
    {
        ApiKey = InKey;
    }

    public void AddDynamicCheckList(IDynamicCheckReceiver InReceiver)
    {
        CheckList.Add(InReceiver);
    }


    public void Post<InputT, OutPutT>(
        string InUrl,
        InputT InData,
        System.Action<OutPutT> InCallBack,
        bool InBackground = false)
        where InputT : class
        where OutPutT : Models.ErrorCode.BaseOutput
    {
        ULogger.Log($"Send Post : {InUrl} [Time : {UDateTime.GetCurrentTime()}]");


        //var uiNetwork = (InBackground) ? UUIHandler.Invalid : UInterface.Manager.BroadCast(new UINetworkMessage());
        if (!InBackground)
        {
            Network_StarLock();
        }

        string Json = Newtonsoft.Json.JsonConvert.SerializeObject(InData);
        WebBehaviour.StartCoroutine(WebBehaviour.Post(InUrl, Json, delegate (OutPutT InOutput)
        // (Succeed) 패킷 송수신 성공
        {
            ULogger.Log($"Send Succeed : {InUrl} [Time : {UDateTime.GetCurrentTime()}]");

            if (!InBackground)
            {
                Network_LockRelease();
            }

            // 서버에서 요청이 처리되었다.
            if (InOutput.Error == 0)
            {
                InCallBack?.Invoke(InOutput);
            }
            // 서버에서 요청이 거부되었다.
            else
            {
                ULogger.Error(string.Format("Server Error : {0}/{1}", InOutput.Error, InOutput.ErrorSubCode));
                ShowErrorMessage(InOutput.Error, InOutput.ErrorSubCode, delegate
                {
                    InCallBack?.Invoke(InOutput);
                });
            }
        },
        // (Failed) 패킷 송수신 실패
        delegate (long InResponseCode)
        {
            ULogger.Log($"Send Fail : {InUrl} [Time : {UDateTime.GetCurrentTime()}]");

            if (!InBackground)
            {
                Network_LockRelease();
            }

            // 서버와 통신하지 못했다.
            ULogger.Log(string.Format("Network Error Code : {0}", InResponseCode));

            // 세션 만료
            if (InResponseCode == 401)
            {
                UISystemPopupNoticeController.Show("SessionError_Title", "SesisonError_Message", new UISystemPopupButton(Applications.Quit), false, false);
            }
            else
            {
                // 통신 자체가 불가한 상황.
                if (InResponseCode == 0)
                {
                    ShowRetryOrRestartMessage("NetworkError_Title", "NetworkError_Message", delegate
                    {
                        Post<InputT, OutPutT>(InUrl, InData, InCallBack);
                    });
                }
                // 잘못된 요청으로 처리되지 못함.
                else if (InResponseCode == 400)
                {
                    ShowRetryOrRestartMessage("ProtocolError_Title", "ProtocolError_Message", delegate
                    {
                        Post<InputT, OutPutT>(InUrl, InData, InCallBack);
                    });
                }
                // 서버 오류로 명령이 처리되지 못하는 상황.
                else if (InResponseCode == 500)
                {
                    UISystemPopupNoticeController.Show("ServerFail_Title", "ServerFail_Message");
                }
                // 나머지 예외처리.
                else
                {
                    ULogger.Error($"ResponseCode : {InResponseCode}");
                    UISystemPopupNoticeController.Show("UnknownError_Title", "UnknownError_Message", new UISystemPopupButton(Applications.Restart), false, false);
                }
            }
        }));
    }

    private void ShowErrorMessage(int ErrorNo, string InSubCode, System.Action InCallback)
    {
        string title = ULocalize.Manager.GetString(eLangCategory.UI, "ServerError_Title");
        string confirm = ULocalize.Manager.GetString(eLangCategory.UI, "Popup_Confirm");

        // 서버가 에러를 보내줬다.
        using (var DataTrunk = GameRecord.GetServerError())
        {
            var Data = DataTrunk.GetValue();
            if (Data != null)
            {
                AssetErrorServerData Error = Data.GetData(ErrorNo);
                if (null != Error)
                {
                    string error = ULocalize.Manager.GetString(eLangCategory.Error, Error.GetID().ToString());

                    // 메세지박스 보여주고 확인 클릭 후 전달.
                    UISystemPopupNoticeController.Show(title, error, new UISystemPopupButton(InCallback, confirm, true), true, true, false);
                    return;
                }
            }
        }
        string message = string.Format(ULocalize.Manager.GetString(eLangCategory.UI, "ServerError_Message"), ErrorNo);
        UISystemPopupNoticeController.Show(title, message, new UISystemPopupButton(InCallback, confirm, true), true, true, false);
    }

    private void ShowRetryOrRestartMessage(string InTitle, string InMessage, System.Action InCallbck = null)
    {
        var uiNetwork = UInterface.Manager.Show<UINetworkController>(EUILayer.SystemPopup.ToInt());
        if (uiNetwork != UUIHandler.Invalid)
        {
            UInput.Manager?.GetKeyCode()?.SetActive(false);
        }
        PlatformManager.Instance.CheckMaintenance(delegate (Platform.Service.Result InResult)
        {
            if (uiNetwork != UUIHandler.Invalid)
            {
                UInterface.Manager.SingleCast(uiNetwork, new UINetworkMessage());
                UInput.Manager?.GetKeyCode()?.SetActive(true);
            }
            if (InResult != null && InResult.IsSucceed())
            {
                UISystemPopupQuestionController.Show(InTitle, InMessage, new UISystemPopupButton(InCallbck, "Network_Retry"), new UISystemPopupButton(Applications.Quit, "Network_Quit"), false, false);
            }
            else if (InResult != null && InResult.Type == Platform.Service.Result.Types.NeedExit)
            {
                //  이시점은 하이브 점검중 메세지를 닫은 상황이라 바로 종료.
                Applications.Quit();
            }
            else
            {
                // 알수 없는 네트워크 오류
                UISystemPopupQuestionController.Show(InTitle, InMessage, new UISystemPopupButton(InCallbck, "Network_Retry"), new UISystemPopupButton(Applications.Quit, "Network_Quit"), false, false);
            }
        });        
    }

    //public void Update(float InDeltaTime)
    //{
    //    if (Login == false)
    //    {
    //        return;
    //    }


    //    DeltaTime += InDeltaTime;

    //    if (DeltaTime >= UpdateTime)
    //    {
    //        DeltaTime = 0f;
    //        SendServerSync(TranslationUID, GameEventUID);
    //    }
    //}


    private void NextUpdateTimeCheck()
    {
        System.DateTime NextTime = System.DateTime.MaxValue;
        for (int i = 0; i < CheckList.Count; ++i)
        {
            var Date =  CheckList[i].GetNextDateTime();

            if(NextTime > Date)
            {
                NextTime = Date;
            }
        }

        System.DateTime PublicUpdateTime = UDateTime.GetCurrentTime().AddSeconds(UpdateTime);

        if(PublicUpdateTime < NextTime)
        {
            NextTime = PublicUpdateTime;
        }

        URemainTimeData TimeData = new URemainTimeData(eTimeStaticKey.NetworkSyncKey, NextTime, eSendEventType.eLobby);
        UTimeManager.Manager.AddTimeEvent(TimeData);
    }

    private System.Action ServerSyncCallBack = null;
    public void SendServerSync(System.Action InCallBack = null)
    {
        ULogger.Log("Send Server Sync");

        Models.DynamicTable.DynamicTableInfo.Input InputData = new Models.DynamicTable.DynamicTableInfo.Input();
        InputData.Locale = PlatformManager.Instance.GetCountry();
        InputData.TranslationUID = TranslationManager.Manager.TranslationUID;
        InputData.GameEventUID = GameEventManager.Manager.GameEventUID;
        InputData.PremiumShopUID = ShopManager.Manager.PremiumShopUID;
        InputData.LoginMarket = PlatformManager.Instance.GetMarket();
        InputData.AttendBoardRecordUID = AttendManager.Manager.AttendBoardRecordUID;

        ServerSyncCallBack = InCallBack;

        Post<Models.DynamicTable.DynamicTableInfo.Input, Models.DynamicTable.DynamicTableInfo.Output>(
            "/DynamicTable/dynamic_tableinfo",
            InputData,
            SetServerSync,
            InCallBack == null ? true : false);
    }

    private void SetServerSync(Models.DynamicTable.DynamicTableInfo.Output OutPut)
    {
        if (OutPut.Error == 0)
        {
            TranslationManager.Manager.SetTranslationInfo(OutPut.TranslationUID, OutPut.TranslationInfos);
            CountLimitManager.Manager.SetCountLimitRecordInfos(OutPut.CountLimitRecordUID, OutPut.CountLimitRecordInfos);
            ShopManager.Manager.SetShopInfos(OutPut.PremiumShopUID, OutPut.PremiumShopInfos);
            GameEventManager.Manager.SetGameEventInfos(OutPut.GameEventUID, OutPut.GameEventInfos);

            AttendManager.Manager.SetAttendBoardInfos(OutPut.AttendBoardRecordUID, OutPut.AttendBoardInfos);

            ShopManager.Manager.SetShopActiveTriggerRecordUID(OutPut.ShopActiveTriggerRecordUID);
            ShopManager.Manager.SetActiveTriggerRecordInfos(OutPut.ShopActiveTriggerRecordInfos);
        }

        NextUpdateTimeCheck();
        LastUpdate_ServerSyncTime = UDateTime.GetCurrentTime();

        if (ServerSyncCallBack != null)
        {
            ServerSyncCallBack.Invoke();
            ServerSyncCallBack = null;
        }
    }

    public void OnMessage(IMediatorSource InSender, int InKey)
    {
        if((int)eTimeStaticKey.NetworkSyncKey == InKey)
        {
            SendServerSync();
        }
    }

    public bool Check_LastUpdate_ServerSyncTime()
    {
        return LastUpdate_ServerSyncTime < System.DateTime.MaxValue;
    }

    public static void Network_StarLock()
    {
        var Handler = UInterface.Manager.Show<UINetworkController>(EUILayer.SystemPopup.ToInt());
        UInterface.Manager.SingleCast(Handler, new UINetworkMessage(true));
        UInput.Manager?.GetKeyCode()?.SetActive(false);
        UInterface.Manager.EventBlock(true);
    }

    public static void Network_LockRelease()
    {
        UInterface.Manager.BroadCast(new UINetworkMessage(false));
        UInput.Manager?.GetKeyCode()?.SetActive(true);
        UInterface.Manager.EventBlock(false);
    }
}