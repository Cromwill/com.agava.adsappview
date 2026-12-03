using System;
using UnityEngine.Scripting;

namespace AdsAppView.DTO
{
    [Preserve, Serializable]
    public class UpdateAppInfo
    {
        public string app_id;
        public string store_id;
        public int update_bundle;
        public string store_link;
    }
}
