using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Responses
{
    [DataContract]
    public class ResetPasswordResponse : PlainResponse
    {
        /// <summary>
        /// This will contain something like "An email has been sent to xxx@outlook.com with a link to reset your password."
        /// </summary>
        [DataMember]
        public string Message;
    }
}
