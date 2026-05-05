using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    [DataContract]
    public class ResetPasswordRequest
    {
        /// <summary>
        /// The username the user forgot his password for
        /// </summary>
        [DataMember]
        public string Username;

        /// <summary>
        /// The email associated with the user's account. Helps reduce spam, so that someone doesn't try resetting random usernames.
        /// </summary>
        [DataMember]
        public string Email;
    }
}
