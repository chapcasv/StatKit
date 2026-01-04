using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Common
{
    [Serializable]
    public class GameAccount : BaseModel
    {
        public int id;
        public string characterName;
        public string username;
        public AccountBannedStatus bannedStatus;
        public string characterData;
        public int iapFraudCheck;
        public GameServer server;
        
        public GameAccount() : base()
        {
        }

    }
}

