using MCP.DataModels.BaseModels;
using MCP.Mmo.Utils;
using MCP.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class BaseMmoRequest : BaseModel
    {
        public string serverIp = "";
        public string username = "";
        public string characterName = "";
        public string deviceId = "";
        public string deviceOs = "";
        public string appVersion = "";
        private string httpMethod = UnityWebRequest.kHttpVerbPOST;

        private Dictionary<string, string> headers = new Dictionary<string, string>();
        public BaseMmoRequest() : base()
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

            this.deviceId = UnityUtils.GetDeviceID();
            this.deviceOs = UnityUtils.GetDeviceOS();

            this.appVersion = Application.version;
        }

        private void PrepareRequestHeaders()
        {
            headers.Add(MmoApiSettings.HEADER_DEVICE_UUID, this.deviceId);
            headers.Add(MmoApiSettings.HEADER_CONTENT_TYPE, "application/json");
            headers.Add(MmoApiSettings.HEADER_ACCEPT, "application/json");
        }
    }
}

