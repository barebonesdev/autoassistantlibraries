using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    /// <summary>
    /// This is rarely used. The usage situation is as follows:
    /// <br></br><br></br>
    ///   1) User has previously logged in on the device before.
    ///   2) User currently logged out of their account on the device.
    ///   3) While logged out, the user changed their online password from another device.
    ///   4) Now user tries to log in using their new password.
    ///   5) Device notices that the username matches one of the accounts, but the password isn't equal.
    ///   6) Device then takes the AccountId, Username, and the password the user entered, and sends a CheckPasswordResponse.
    ///   7) If the response comes back without an error, then the new password is correct. The device updates the locally-stored password, and logs the user in.
    ///   8) However, if the response had an error, the device would tell the user that their password didn't match.
    /// </summary>
    [DataContract]
    public class CheckPasswordRequest
    {
        /// <summary>
        /// If possible, provide the account ID. If you don't have it, it'll locate their account by their username.
        /// </summary>
        [DataMember]
        public long AccountId;

        /// <summary>
        /// You must provide their username.
        /// </summary>
        [DataMember]
        public string Username;

        /// <summary>
        /// This is the new password the user entered, that doesn't match your local storage.
        /// </summary>
        [DataMember]
        public string PasswordToTry;
    }
}
