using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class ServiceResultMessages
    {
#region fields
        private bool? hasResultMessages;
        private bool hasResultMessagesSpecified;
        private ResultMessage[] resultMessages;
#endregion fields

#region properties
        public bool? HasResultMessages
        {
            get { return this.hasResultMessages; }
            set { this.hasResultMessages = value; }
        }

        public bool HasResultMessagesSpecified
        {
            get { return this.hasResultMessagesSpecified; } 
            set { this.hasResultMessagesSpecified = value; }
        }

        public ResultMessage[] ResultMessages
        {
            get { return this.resultMessages; }
            set { this.resultMessages = value; }
        }
#endregion properties

#region constructors
        public ServiceResultMessages() { }

        public ServiceResultMessages(bool? hasResultMessages, bool hasResultMessagesSpecified, ResultMessage[] resultMessages)
        {
            this.hasResultMessages          = hasResultMessages;
            this.hasResultMessagesSpecified = hasResultMessagesSpecified;
            this.resultMessages             = resultMessages;
        }
#endregion constructors

#region class_factory
        public static ServiceResultMessages GetServiceResultMessages(bool? hasResultMessages, bool hasResultMessagesSpecified, ResultMessage[] resultMessages)
        {
            return new ServiceResultMessages
            {
                HasResultMessages           = hasResultMessages,
                HasResultMessagesSpecified  = hasResultMessagesSpecified,
                ResultMessages              =  resultMessages
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
