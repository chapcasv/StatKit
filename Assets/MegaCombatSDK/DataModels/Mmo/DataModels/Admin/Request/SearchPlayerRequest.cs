using System;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class SearchPlayerRequest : BaseMmoAdminRequest
    {
        public string username = "";
        public SearchPlayerRequest(string username) : base()
        {
            this.username = username;
        }
    }
}
