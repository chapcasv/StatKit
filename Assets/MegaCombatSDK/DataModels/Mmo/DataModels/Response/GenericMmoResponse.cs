using System;

namespace MCP.Mmo.DataModels.Response
{
    [Serializable]
    public class GenericMmoResponse<TResponse> : BaseMmoResponse where TResponse : BaseMmoResponse
    {
        public int code = 0;
        public int status = 0;
        public string error = "";
        public TResponse data;
        public string checksum = "";
    }
}
