using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace AutoAssistantLibrary.Items
{
    [DataContract]
    public abstract class BaseSyncItem
    {
        /// <summary>
        /// This always must be set.
        /// </summary>
        [DataMember]
        public Guid Identifier { get; set; }

        /// <summary>
        /// If using the app API, this always must be set. The web API will automatically use current time.
        /// </summary>
        [DataMember]
        public DateTime Updated { get; set; }

        /// <summary>
        /// DateCreated is only used when adding new items. When editing, DateCreated will be ignored.
        /// </summary>
        [DataMember]
        public DateTime? DateCreated { get; set; }

        public Dictionary<string, object> GetValues()
        {
            Dictionary<string, object> answer = new Dictionary<string, object>();

            var props = this.GetType().GetRuntimeProperties();

            foreach (var p in props)
            {
                var attr = p.GetCustomAttribute<EditableValueAttribute>();
                if (attr != null)
                {
                    object val = p.GetValue(this);
                    if (val != null)
                    {
                        answer.Add(attr.SqlName != null ? attr.SqlName : p.Name, val);
                    }
                }
            }

            return answer;
        }

        public class EditableValueAttribute : Attribute
        {
            public EditableValueAttribute()
            {

            }

            public string SqlName { get; set; }
        }
    }
}
