using MCP.Mmo.DataModels.Common;
using System;
using System.Collections.Generic;

namespace MCP.Mmo.DataModels.Response.Admin
{
    [Serializable]
    public class GetRequestBannedUsersResponse : BaseMmoResponse
    {
        public List<GameAccount> requestBannedAccounts;
    }

}
