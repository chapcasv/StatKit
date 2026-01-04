using MCP.Mmo.DataModels.Common;
using System;

namespace MCP.Mmo.DataModels.Admin.Request
{
    [Serializable]
    public class CompleteAdminTaskRequest : BaseMmoAdminRequest
    {
        public int taskId = 0;
        public AdminTaskStatusType taskStatus = AdminTaskStatusType.Pending;
        public CompleteAdminTaskRequest(int taskId, AdminTaskStatusType taskStatus) : base()
        {
            this.taskId = taskId;
            this.taskStatus = taskStatus;
        }
    }
}
