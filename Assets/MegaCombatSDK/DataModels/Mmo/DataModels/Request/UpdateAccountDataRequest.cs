using MCP.DataModel.Utils;
using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class UpdateAccountDataRequest : BaseMmoRequest
    {
        public string characterData = "";
        public string checksum = "";
        public UpdateAccountDataRequest(string characterData, string secretKey) : base()
        {
            this.characterData = characterData;
            this.checksum = (DataUtils.Md5Sum(characterData + secretKey)).Substring(24, 8);
        }

    }
}

