using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class EligibilityMessage
    { 
#region fields
        private int? eligibilityResultCode;
        private bool eligibilityResultCodeSpecified;
        private string serviceProviderMessage;
#endregion fields

#region properties
        public int? EligibilityResultCode
        {
            get { return this.eligibilityResultCode; }
            set { this.eligibilityResultCode = value; }
        }

        public bool EligibilityResultCodeSpecified
        {
            get { return this.eligibilityResultCodeSpecified; } 
            set { this.eligibilityResultCodeSpecified = value; }
        }


        public string ServiceProviderMessage
        {
            get { return this.serviceProviderMessage; }
            set { this.serviceProviderMessage = value; }
        }

#endregion properties

#region constructors
        public EligibilityMessage() { }

        public EligibilityMessage(int? eligibilityResultCode, bool eligibilityResultCodeSpecified, string serviceProviderMessage)
        {
            this.eligibilityResultCode          = eligibilityResultCode;
            this.eligibilityResultCodeSpecified = eligibilityResultCodeSpecified;
            this.serviceProviderMessage         = serviceProviderMessage;
        }
#endregion constructors

#region class_factory
        public static EligibilityMessage GetEligibilityMessage(int? eligibilityResultCode, bool eligibilityResultCodeSpecified, string serviceProviderMessage)
        {
            return new EligibilityMessage
            {
                EligibilityResultCode           = eligibilityResultCode,
                EligibilityResultCodeSpecified  = eligibilityResultCodeSpecified,
                ServiceProviderMessage          = serviceProviderMessage
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
