using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Common
{
    [Serializable]
    public class AdminTask : BaseModel
    {
        public int id;
        public int serverId;
        public string username;
        public string taskName;
        public string taskDetail;
        public int status;
        public GameServer server;
        
        public AdminTask() : base()
        {
        }

    }
}

