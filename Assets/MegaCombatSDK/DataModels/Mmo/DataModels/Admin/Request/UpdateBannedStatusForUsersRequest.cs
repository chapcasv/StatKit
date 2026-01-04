using MCP.DataModels.BaseModels;
using System;
using System.Collections.Generic;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class UpdateBannedStatusForUsersRequest : BaseMmoAdminRequest
    {
        public AccountBannedStatus newBannedStatus = AccountBannedStatus.Banned;
        public List<string> userList = new List<string>();

        public UpdateBannedStatusForUsersRequest() : base()
        {
            
        }

        public UpdateBannedStatusForUsersRequest(AccountBannedStatus newBannedStatus, List<string> userList) : base()
        {
            this.newBannedStatus = newBannedStatus;
            this.userList = userList;
        }
    }
}
