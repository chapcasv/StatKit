namespace MCP.Mmo.DataModels.Common
{
    public enum MmoEventType
    {
        // marketplace, IAP event
        IapCompleted = 100,
        MarketplaceOrderCreated = 101,
        MarketplaceOrderPriceUpdated = 102,
        MarketplaceOrderCancelled = 103,
        MarketplaceOrderCompleted = 104,
        ConfirmPaymentItem = 105
    }

    public enum AdminTaskType
    {
        // sample only
        AddEquipment = 0,
        AddDiadmond = 1,
        AddClanDiadmond = 2
    }

    public enum AdminTaskStatusType
    {
        Pending = 0,
        Completed = 1,
        Failed = 2,
        Cancelled = 3
    }

    public enum CodeActivationResult
    {
        Success = 0,
        CodeUsed = 1,
        CodeDisabled = 2,
        CodeNotFound = 3
    }
}
