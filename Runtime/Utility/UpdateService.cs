using UnityEngine;
using AdsAppView.DTO;
using Newtonsoft.Json;
using System.Collections;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace AdsAppView.Utility
{
    [Preserve]
    public class UpdateService
    {
        private readonly AdsAppAPI _api;
        private readonly int _bundlIdVersion;
        private readonly Store _storeName;

        private bool _isEndPrepare = false;

        public bool NeedUpdateApp { get; private set; } = false;
        public string AppLinkInStore { get; private set; }

        public UpdateService(AdsAppAPI api, int bundlIdVersion, Store storeName)
        {
            _api = api;
            _bundlIdVersion = bundlIdVersion;
            _storeName = storeName;
        }

        public IEnumerator Preparing()
        {
            yield return new WaitUntil(() => _api.Initialized);
            yield return null;

            GetUpdateAppInfo();
            yield return new WaitUntil(() => _isEndPrepare);
        }

        public async void GetUpdateAppInfo()
        {
            AppData newData = new() { app_id = Application.identifier, store_id = _storeName.ToString(), platform = "" };
            var updateInfoResponse = await _api.GetUpdatePopupInfo("UpdateApp", "get-update-config", newData);

            if (updateInfoResponse.statusCode == UnityWebRequest.Result.Success)
            {
                if (string.IsNullOrEmpty(updateInfoResponse.body))
                {
                    Debug.LogError($"<color=yellow>Update service:</color> Fail to recieve app link: is Null");
                    NeedUpdateApp = false;
                }
                else
                {
                    UpdateAppInfo appLinks = JsonConvert.DeserializeObject<UpdateAppInfo>(updateInfoResponse.body);

                    Debug.Log($"<color=yellow>Update service:</color> AppId - {appLinks.app_id}, store_id - {appLinks.store_id}\n" +
                        $"update_bundle - {appLinks.update_bundle},  store_link - {appLinks.store_link}");

                    AppLinkInStore = appLinks.store_link;
                    NeedUpdateApp = _bundlIdVersion < appLinks.update_bundle;
                }
            }
            else
            {
                Debug.LogError($"<color=yellow>Update service:</color> Fail to recieve app link: " + updateInfoResponse.statusCode);
                NeedUpdateApp = false;
            }

            _isEndPrepare = true;
        }
    }
}
