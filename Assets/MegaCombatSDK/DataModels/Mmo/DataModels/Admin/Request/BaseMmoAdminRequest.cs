using MCP.DataModels.BaseModels;
using MCP.Mmo.Utils;
using MCP.Unity;
using System;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class BaseMmoAdminRequest : BaseModel
    {
        public string adminDeviceId = "";
        public string adminDeviceOS = "";

        private string httpMethod = UnityWebRequest.kHttpVerbPOST;

        private Dictionary<string, string> headers = new Dictionary<string, string>();
        public BaseMmoAdminRequest() : base()
        {
            PrepareCommonFields();
            PrepareRequestHeaders();
        }

        public void SetPOSTMethod()
        {
            this.httpMethod = UnityWebRequest.kHttpVerbPOST;
        }

        public void SetGETMethod()
        {
            this.httpMethod = UnityWebRequest.kHttpVerbGET;
        }

        public void SetPUTMethod()
        {
            this.httpMethod = UnityWebRequest.kHttpVerbPUT;
        }

        public string GetHttpMethod()
        {
            return this.httpMethod;
        }

        public Dictionary<string, string> GetRequestHeaders()
        {
            return this.headers;
        }

        private void PrepareCommonFields()
        {
            this.adminDeviceId = UnityUtils.GetDeviceID();
            this.adminDeviceOS = UnityUtils.GetDeviceOS();
        }

        private void PrepareRequestHeaders()
        {
            headers.Add(MmoApiSettings.HEADER_DEVICE_UUID, this.adminDeviceId);
            headers.Add(MmoApiSettings.HEADER_CONTENT_TYPE, "application/json");
            headers.Add(MmoApiSettings.HEADER_ACCEPT, "application/json");
        }
    }
}
