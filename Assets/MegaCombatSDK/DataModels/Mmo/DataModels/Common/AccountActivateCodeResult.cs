using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Common
{
    [Serializable]
    public class AccountActivateCodeResult : BaseModel
    {
        public string activationCode;
        public string username;
        public int productId;
        public DateTime activated;
        public string dealerName;
        public string activatedMessage = "";
        public CodeActivationResult activatedStatus = CodeActivationResult.CodeUsed;
        
        public AccountActivateCodeResult() : base()
        {

        }
    }
}

