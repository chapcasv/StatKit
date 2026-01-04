using MCP.DataModel.Utils;
using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class RegisterBuildHashRequest : BaseMmoRequest
    {
        public int buildNumber;
        public string buildHash;
        public string checksum;
        public RegisterBuildHashRequest(string appVersion, int buildNumber, string buildHash, string secrectKey) : base()
        {
            this.appVersion = appVersion;
            this.buildNumber = buildNumber;
            this.buildHash = buildHash;
            this.checksum = DataUtils.Md5Sum(appVersion + buildNumber + buildHash + secrectKey).Substring(24, 8);
        }
    }
}

