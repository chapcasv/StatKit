using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class UpdateAccountBannedStatusRequest : BaseMmoRequest
    {
        public AccountBannedStatus bannedStatus = AccountBannedStatus.Banned;
        public UpdateAccountBannedStatusRequest(AccountBannedStatus bannedStatus) : base()
        {
            this.bannedStatus = bannedStatus;
            
        }
    }
}

