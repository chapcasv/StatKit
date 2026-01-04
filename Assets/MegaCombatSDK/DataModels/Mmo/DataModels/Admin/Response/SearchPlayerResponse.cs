using MCP.Mmo.DataModels.Common;
using System;
using System.Collections.Generic;

namespace MCP.Mmo.DataModels.Response.Admin
{
    [Serializable]
    public class SearchPlayerResponse : BaseMmoResponse
    {
        public List<GameAccount> accounts;
    }

}
