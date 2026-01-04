using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Response
{
    [Serializable]
    public class GetAccountBannedStatusResponse : BaseMmoResponse
    {
        public string username = "";
        public AccountBannedStatus bannedStatus = AccountBannedStatus.Unbanned;
    }

}
