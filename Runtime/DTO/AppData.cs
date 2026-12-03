using System;
using UnityEngine.Scripting;

namespace AdsAppView.DTO
{
    [Preserve, Serializable]
    public class AppData
    {
        public string app_id;
        public string store_id;
        public string platform;
    }
}
