using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Responses
{
    [DataContract]
    public class GetEmailResponse : PlainResponse
    {
        /// <summary>
        /// The current email on the account.
        /// </summary>
        [DataMember]
        public string Email;
    }
}
