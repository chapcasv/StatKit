using MCP.DataModels.BaseModels;
using System;

namespace MCP.Mmo.DataModels.Common
{
    [Serializable]
    public class BuildHash : BaseModel
    {
        public int id;
        public string appVersion;
        public int buildNumber;
        public string buildHash;

        public BuildHash() : base()
        {
        }

    }
}

