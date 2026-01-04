using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Common
{
    [Serializable]
    public class GameServer : BaseModel
    {
        public int id;
        public string server_ip;
        public string server_name;

        public GameServer() : base()
        {
        }

    }
}

