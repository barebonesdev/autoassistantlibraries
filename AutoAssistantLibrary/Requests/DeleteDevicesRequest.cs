using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    [DataContract]
    public class DeleteDevicesRequest : PartialRequestWithCredentials
    {
        [DataMember]
        public List<int> DeviceIdsToDelete;
    }
}
