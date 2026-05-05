using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Items
{
    [DataContract]
    public class SyncItemMaintenanceRecordEntry : BaseSyncItemUnderVehicle
    {
        [DataMember]
        [EditableValueAttribute]
        public string Title { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public string DoneBy { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? Mileage { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public DateTime? Date { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public decimal? Cost { get; set; }

        [DataMember]
        [EditableValueAttribute]
        public string Details { get; set; }

        /// <summary>
        /// Only used by server for SQL. Shouldn't be used by anything else.
        /// </summary>
        [EditableValue]
        public string RawServicesPerformed
        {
            get
            {
                if (ServicesPerformed == null)
                {
                    return null;
                }

                return string.Join(",", ServicesPerformed);
            }
            set
            {
                if (value == null)
                {
                    ServicesPerformed = null;
                }
                else
                {
                    string[] guidStrings = value.Split(',');
                    List<Guid> answer = new List<Guid>();
                    foreach (var s in guidStrings)
                    {
                        Guid g;
                        if (Guid.TryParse(s, out g))
                        {
                            answer.Add(g);
                        }
                    }

                    ServicesPerformed = answer.ToArray();
                }
            }
        }

        [DataMember]
        public Guid[] ServicesPerformed { get; set; }
    }
}
