using MCP.Mmo.DataModels.Admin.Request;
using System;

namespace MCP.Mmo.DataModels.Request
{
    [Serializable]
    public class SendOtpRequest : BaseMmoAdminRequest
    {
        public string otp = "";
        public string email = "";
        
        public SendOtpRequest() : base()
        {
        }

        public SendOtpRequest(string otp, string email)
        {
            this.otp = otp;
            this.email = email;
        }
    }
}

