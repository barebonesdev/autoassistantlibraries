using AutoAssistantLibrary.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    [DataContract]
    public class SyncRequest : PartialRequestWithCredentials, IModifyItemsRequest
    {
        [DataMember]
        public long DeviceId;

        [DataMember]
        public ModifyItemsSet<SyncItemVehicle> Vehicles { get; set; }

        [DataMember]
        public ModifyItemsSet<SyncItemFuelEntry> Fuel { get; set; }

        [DataMember]
        public ModifyItemsSet<SyncItemMaintenanceScheduleItem> MaintenanceSchedule { get; set; }

        [DataMember]
        public ModifyItemsSet<SyncItemMaintenanceRecordEntry> MaintenanceRecords { get; set; }

        [DataMember]
        public string PushChannel = "";

        [DataMember]
        public string Platform;

        [DataMember]
        public string AppName;

        [DataMember]
        public string AppVersion;

        [DataMember]
        public int SyncVersion;

        [DataMember]
        public int MaxItemsToReturn = int.MaxValue;

        /// <summary>
        /// Specify this to load the next page of results
        /// </summary>
        [DataMember]
        public string Page;

        public int GetCurrentChangeNumberVehicles()
        {
            return Vehicles != null ? Vehicles.CurrentChangeNumber : 0;
        }

        public int GetCurrentChangeNumberFuel()
        {
            return Fuel != null ? Fuel.CurrentChangeNumber : 0;
        }

        public int GetCurrentChangeNumberMaintenanceSchedule()
        {
            return MaintenanceSchedule != null ? MaintenanceSchedule.CurrentChangeNumber : 0;
        }

        public int GetCurrentChangeNumberMaintenanceRecords()
        {
            return MaintenanceRecords != null ? MaintenanceRecords.CurrentChangeNumber : 0;
        }
    }
}
