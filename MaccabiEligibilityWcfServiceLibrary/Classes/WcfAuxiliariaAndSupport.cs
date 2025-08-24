using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class WcfAuxiliariaAndSupport
    {
#region fields
        private string wcfServiceStatus;
        private string errLogFileStatus;
#endregion fields

#region properties
        public string WcfServiceStatus
        {
            get { return this.wcfServiceStatus; }
            set { this.wcfServiceStatus = value; }
        }

        public string ErrLogFileStatus
        {
            get { return this.errLogFileStatus; } 
            set { this.errLogFileStatus = value; }
        }
#endregion properties

#region constructors
        public WcfAuxiliariaAndSupport() { }

        public WcfAuxiliariaAndSupport(string wcfServiceStatus, string errLogFileStatus)
        {
            this.wcfServiceStatus   = wcfServiceStatus;
            this.errLogFileStatus   = errLogFileStatus;
        }
#endregion constructors

#region class_factory
        public static WcfAuxiliariaAndSupport GetWcfAuxiliariaAndSupportData(string wcfServiceStatus, string errLogFileStatus)
        {
            return new WcfAuxiliariaAndSupport
            {
                WcfServiceStatus    = wcfServiceStatus,
                ErrLogFileStatus    = errLogFileStatus
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
