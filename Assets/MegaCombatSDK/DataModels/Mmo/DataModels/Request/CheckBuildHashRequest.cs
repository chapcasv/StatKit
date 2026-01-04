using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class CheckBuildHashRequest : BaseMmoRequest
    {
        public int buildNumber;
        public string buildHash;
        
        public CheckBuildHashRequest(int buildNumber, string buildHash) : base()
        {
            this.buildNumber = buildNumber;
            this.buildHash = buildHash;
        }
    }
}

