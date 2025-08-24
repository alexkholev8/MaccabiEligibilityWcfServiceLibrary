using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class Eligibility
    {
#region fields
        private int? eligibilityReferenceCode;
        private bool eligibilityReferenceCodeSpecified;
        private bool? isEligible;
        private bool isEligibleSpecified;
#endregion fields

#region properties
        public int? EligibilityReferenceCode
        {
            get { return this.eligibilityReferenceCode; }
            set { this.eligibilityReferenceCode = value; }
        }

        public bool EligibilityReferenceCodeSpecified
        {
            get { return this.eligibilityReferenceCodeSpecified; } 
            set { this.eligibilityReferenceCodeSpecified = value; }
        }


        public bool? IsEligible
        {
            get { return this.isEligible; }
            set { this.isEligible = value; }
        }

        public bool IsEligibleSpecified
        {
            get { return this.isEligibleSpecified; }
            set { this.isEligibleSpecified = value; }
        }
#endregion properties

#region constructors
        public Eligibility() { }

        public Eligibility(int? eligibilityReferenceCode, bool eligibilityReferenceCodeSpecified, bool? isEligible, bool isEligibleSpecified)
        {
            this.eligibilityReferenceCode           = eligibilityReferenceCode;
            this.eligibilityReferenceCodeSpecified  = eligibilityReferenceCodeSpecified;
            this.isEligible                         = isEligible;
            this.isEligibleSpecified                = isEligibleSpecified;
        }
#endregion constructors

#region class_factory
        public static Eligibility GetEligibility(int? eligibilityReferenceCode, bool eligibilityReferenceCodeSpecified, bool? isEligible, bool isEligibleSpecified)
        {
            return new Eligibility
            {
                EligibilityReferenceCode            = eligibilityReferenceCode,
                EligibilityReferenceCodeSpecified   = eligibilityReferenceCodeSpecified,
                IsEligible                          = isEligible,
                IsEligibleSpecified                 = isEligibleSpecified
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
