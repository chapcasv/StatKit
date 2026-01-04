using System;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class CreateAdminTaskRequest : BaseMmoAdminRequest
    {
        public int userId = 0;
        public string taskName = "";
        public string taskDetail = "";
        public CreateAdminTaskRequest(int userId, string taskName, string taskDetail) : base()
        {
            this.userId = userId;
            this.taskName = taskName;
            this.taskDetail = taskDetail;
        }
    }
}
