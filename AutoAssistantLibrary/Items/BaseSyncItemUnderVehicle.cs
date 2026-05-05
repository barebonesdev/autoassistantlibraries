using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Items
{
    [DataContract]
    public class BaseSyncItemUnderVehicle : BaseSyncItem
    {
        [DataMember]
        [EditableValueAttribute]
        public Guid? VehicleIdentifier { get; set; }
    }
}
