using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Items
{
    [DataContract]
    public class SyncItemVehicle : BaseSyncItem
    {
        [DataMember]
        [EditableValue]
        public string Nickname { get; set; }

        [DataMember]
        [EditableValue]
        public string Make { get; set; }

        [DataMember]
        [EditableValue]
        public string Model { get; set; }

        [DataMember]
        [EditableValue]
        public string Year { get; set; }

        [DataMember]
        [EditableValue]
        public string LicensePlate { get; set; }

        [DataMember]
        [EditableValue]
        public string VIN { get; set; }

        [DataMember]
        [EditableValue]
        public string Notes { get; set; }

        [DataMember]
        [EditableValue]
        public DateTime? DatePurchased { get; set; }

        [DataMember]
        [EditableValue]
        public decimal? InitialMileage { get; set; }

        [DataMember]
        [EditableValue]
        public string PurchasedFrom { get; set; }

        [DataMember]
        [EditableValue]
        public string AmountPurchasedFor { get; set; }
    }
}
