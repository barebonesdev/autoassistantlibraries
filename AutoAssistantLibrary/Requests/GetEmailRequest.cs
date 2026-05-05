using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    /// <summary>
    /// This request retrieves the online-stored email address for their account. Useful for if you're showing the username what their email linked to their account currently is.
    /// </summary>
    [DataContract]
    public class GetEmailRequest : PartialRequestWithCredentials
    {
    }
}
