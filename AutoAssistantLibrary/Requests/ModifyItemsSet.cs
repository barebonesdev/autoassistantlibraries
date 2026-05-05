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
    public class ModifyItemsSet<T> where T : BaseSyncItem
    {
        /// <summary>
        /// Your device must store this number. Every time you sync you'll get a ChangeNumber to represent what version of the data your device currently received. Should be 0 the first time you initiate a sync.
        /// </summary>
        [DataMember]
        public int CurrentChangeNumber { get; set; }

        /// <summary>
        /// This can be partial updates to items
        /// </summary>
        [DataMember]
        public IEnumerable<T> Updates { get; set; }

        [DataMember]
        public IEnumerable<Guid> Deletes { get; set; }

        [DataMember]
        public bool ReSyncNeeded { get; set; }
    }
}
