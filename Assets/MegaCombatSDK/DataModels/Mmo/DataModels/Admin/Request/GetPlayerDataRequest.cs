using System;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class GetPlayerDataRequest : BaseMmoAdminRequest
    {
        public int userId = 0;
        public GetPlayerDataRequest(int userId) : base()
        {
            this.userId = userId;
        }
    }
}
