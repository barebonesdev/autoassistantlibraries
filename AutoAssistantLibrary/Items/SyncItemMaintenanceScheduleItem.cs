using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Items
{
    [DataContract]
    public class SyncItemMaintenanceScheduleItem : BaseSyncItemUnderVehicle
    {
        [DataMember]
        [EditableValueAttribute]
        public string Title { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public string Details { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? MileageInterval { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public short? MonthInterval { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? EstimatedCost { get; set; }
    }
}
