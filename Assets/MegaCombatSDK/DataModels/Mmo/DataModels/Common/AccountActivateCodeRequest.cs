using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Common
{
    [Serializable]
    public class AccountActivateCodeRequest : BaseModel
    {
        public string activationCode;
        public string username;
        
        public AccountActivateCodeRequest() : base()
        {
        }

        public AccountActivateCodeRequest(string activationCode, string username) : base ()
        {
            this.activationCode = activationCode;
            this.username = username;
        }

    }
}

