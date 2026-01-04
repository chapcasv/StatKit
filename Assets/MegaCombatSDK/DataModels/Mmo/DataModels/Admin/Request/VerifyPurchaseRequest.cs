using MCP.Mmo.DataModels.Admin.Request;
using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class VerifyPurchaseRequest : BaseMmoAdminRequest
    {
        public string username = "";
        public string packageName = "";
        public string productId = "";
        public string receipt = "";
        public string transactionId = "";
        public string deviceOS = "";
        
        public VerifyPurchaseRequest() : base()
        {
        }

        public VerifyPurchaseRequest(string packageName, string productId, string receipt, string transactionId, string deviceOS, string username)
        {
            this.username = username;
            this.packageName = packageName;
            this.productId = productId;
            this.receipt = receipt;
            this.transactionId = transactionId;
            this.deviceOS = deviceOS;
        }
    }
}

