using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Items
{
    [DataContract]
    public class SyncItemFuelEntry : BaseSyncItemUnderVehicle
    {
        [DataMember]
        [EditableValue]
        public DateTime? Date { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? CostPerGallon { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? Gallons { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public string StoreName { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public string Location { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public FuelTypes? FuelType { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? Mileage { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public bool? PartialFill { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public bool? SkippedEnteringPreviousFillup { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public string Notes { get; set; }

        public enum FuelTypes
        {
            // Order matters, do not change order
            None,
            Oct87,
            Oct89,
            Oct91,
            Diesel
        }
    }
}
