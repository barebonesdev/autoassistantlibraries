using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    [DataContract]
    public class CreateAccountRequest
    {
        /// <summary>
        /// Max length is 50, no min length (must not be empty though).
        /// </summary>
        [DataMember]
        public string Username;

        [DataMember]
        public string Password;

        [DataMember]
        public string Email;

        [DataMember]
        public bool AddDevice;
    }
}
