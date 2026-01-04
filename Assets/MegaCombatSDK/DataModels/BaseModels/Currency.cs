using System;
namespace MCP.DataModels.BaseModels
{
    [Serializable]
    public class CurrencyData : BaseModel
    {
        public int value;
        public CurrencyType currencyType;

        public CurrencyData()
        {

        }

        public CurrencyData(CurrencyType type, int v)
        {
            currencyType = type;
            value = v;
        }
    }
}