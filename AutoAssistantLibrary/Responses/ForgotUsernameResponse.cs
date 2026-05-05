using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Responses
{
    [DataContract]
    public class ForgotUsernameResponse : PlainResponse
    {
        [DataMember]
        public List<string> Usernames;
    }
}
