using System;

namespace MCP.Mmo.DataModels.Response
{
    [Serializable]
    public class VerifyPurchaseResponse : BaseMmoResponse
    {
        public string packageName = "";
        public string productId = "";
        public string purchaseToken = "";
        public string transactionId = "";
        public bool isValidTransaction = false;
    }
}
