using AutoAssistantLibrary.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace AutoAssistantLibrary.Responses
{
    [DataContract]
    public class SyncResponse : PlainResponse
    {
        public const string NO_ACCOUNT = "No account under that username exists. Check your username.";
        public const string USERNAME_CHANGED = "Your username doesn't match your account. Maybe you've changed your username?";
        public const string INCORRECT_PASSWORD = "Incorrect password.";
        public const string DEVICE_NOT_FOUND = "Couldn't find your device. Maybe it was deleted?";
        public const string NO_DEVICE = "No device is set.";
        public const string NO_PASSWORD = "No password was inputted.";
        public const string NO_USERNAME = "No username was inputted.";
        public const string INCORRECT_CREDENTIALS = "Incorrect credentials.";
        public const string USERNAME_ALREADY_EXISTS = "That username already exists. Try a different username.";

        [DataMember]
        public ItemsSet<SyncItemVehicle> Vehicles { get; set; }

        [DataMember]
        public ItemsSet<SyncItemFuelEntry> Fuel { get; set; }

        [DataMember]
        public ItemsSet<SyncItemMaintenanceScheduleItem> MaintenanceSchedule { get; set; }

        [DataMember]
        public ItemsSet<SyncItemMaintenanceRecordEntry> MaintenanceRecords { get; set; }

        [DataMember]
        public List<UpdateError> UpdateErrors = new List<UpdateError>();

        [DataContract]
        public class UpdateError
        {
            public enum ErrorType
            {
                IdentifierEmpty,

                Updated_BelowMinSqlDate,
                Updated_AboveMaxSqlDate,

                DateCreated_BelowMinSqlDate,
                DateCreated_AboveMaxSqlDate,

                SqlError
            }

            [DataMember]
            public Guid Identifier;

            [DataMember]
            public ErrorType Error;

            [DataMember]
            public int SqlErrorNumber;

            [DataMember]
            public string SqlErrorMessage;

            public override string ToString()
            {
                return Error + "\n\tIdentifier: " + Identifier + "\n\tSqlErrorNumber: " + SqlErrorNumber + "\n\tSqlErrorMessage: " + SqlErrorMessage;
            }

            public UpdateError() { }

            public UpdateError(ErrorType errorType)
            {
                Error = errorType;
            }

            public UpdateError(BaseSyncItem i, ErrorType errorType)
            {
                Error = errorType;

                if (i != null)
                {
                    Identifier = i.Identifier;
                }
            }
        }

        [DataMember]
        public string NextPage;

        [DataContract]
        public class ItemsSet<T> where T : BaseSyncItem
        {
            /// <summary>
            /// The latest change number for this items set.
            /// </summary>
            [DataMember]
            public int ChangeNumber;

            /// <summary>
            /// A list of the updated (or new) items since the last successful sync.
            /// </summary>
            [DataMember]
            public IEnumerable<T> UpdatedItems;

            /// <summary>
            /// A list of the deleted items since the last successful sync.
            /// </summary>
            [DataMember]
            public IEnumerable<Guid> DeletedItems;
        }
    }
}
