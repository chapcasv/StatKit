using MCP.Mmo.DataModels.Common;
using System;
using System.Collections.Generic;

namespace MCP.Mmo.DataModels.Response.Admin
{
    [Serializable]
    public class ActivateCodesResponse : BaseMmoResponse
    {
        public List<AccountActivateCodeResult> activationResult;
    }

}
