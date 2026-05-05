using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    [DataContract]
    public class LoginCredentials
    {
        /// <summary>
        /// If possible, provide the account ID. Otherwise, leave it at default value of 0.
        /// </summary>
        [DataMember]
        public long AccountId;

        /// <summary>
        /// You must always provide the username. Max length is 50, there is no min.
        /// </summary>
        [DataMember]
        public string Username;

        /// <summary>
        /// The hashed password. You must always provide the password.
        /// </summary>
        [DataMember]
        public string Session;
    }
}
