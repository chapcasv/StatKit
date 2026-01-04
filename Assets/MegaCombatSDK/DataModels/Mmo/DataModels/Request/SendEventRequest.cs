using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class SendEventRequest : BaseMmoRequest
    {
        public string eventName = "";
        public string eventDetails = "";
        public int eventValue = 0;
        
        public SendEventRequest() : base()
        {
        }

        public SendEventRequest(string eventName, string eventDetails, int eventValue)
        {
            this.eventName = eventName;
            this.eventDetails = eventDetails;
            this.eventValue = eventValue;
        }
    }
}

