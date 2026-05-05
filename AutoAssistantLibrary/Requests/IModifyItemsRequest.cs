using AutoAssistantLibrary.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Requests
{
    public interface IModifyItemsRequest
    {
        ModifyItemsSet<SyncItemVehicle> Vehicles { get; set; }

        ModifyItemsSet<SyncItemFuelEntry> Fuel { get; set; }

        ModifyItemsSet<SyncItemMaintenanceScheduleItem> MaintenanceSchedule { get; set; }

        ModifyItemsSet<SyncItemMaintenanceRecordEntry> MaintenanceRecords { get; set; }
    }
}
