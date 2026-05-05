using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Responses
{
    [DataContract]
    public class CreateAccountResponse : PlainResponse
    {
        public static readonly string USERNAME_TAKEN = "This username already exists. Pick a different username. If this is your account, then check your password.";

        [DataMember]
        public long AccountId;
        [DataMember]
        public bool Created;
        [DataMember]
        public bool ExistsButCredentialsMatched;
        [DataMember]
        public int DeviceId;
    }
}
