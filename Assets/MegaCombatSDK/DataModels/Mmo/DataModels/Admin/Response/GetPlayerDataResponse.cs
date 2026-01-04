using MCP.Mmo.DataModels.Common;
using System;

namespace MCP.Mmo.DataModels.Response.Admin
{
    [Serializable]
    public class GetPlayerDataResponse : BaseMmoResponse
    {
        public GameAccount account;
    }

}
