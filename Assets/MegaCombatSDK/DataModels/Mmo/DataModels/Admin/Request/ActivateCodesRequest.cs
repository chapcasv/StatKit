using MCP.Mmo.DataModels.Common;
using System;
using System.Collections.Generic;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class ActivateCodesRequest : BaseMmoAdminRequest
    {
        public List<AccountActivateCodeRequest> activationCodes;
        public ActivateCodesRequest(List<AccountActivateCodeRequest> activationCodes) : base()
        {
            this.activationCodes = activationCodes;
        }
    }
}
