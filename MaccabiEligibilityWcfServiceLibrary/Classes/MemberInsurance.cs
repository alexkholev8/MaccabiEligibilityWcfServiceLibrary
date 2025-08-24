using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class MemberInsurance
    {
#region fields
        private sbyte? code;
        private bool codeSpecified;
        private DateTime? startDate;
        private DateTime? endDate;
        private bool startDateSpecified;
        private bool endDateSpecified;
        private sbyte? isInsuranceExist;
        private bool isInsuranceExistSpecified;
#endregion fields

#region properties
        public sbyte? Code
        {
            get { return this.code; }
            set { this.code = value; }
        }

        public bool CodeSpecified
        {
            get { return this.codeSpecified; } 
            set { this.codeSpecified = value; }
        }

        public DateTime? StartDate
        {
            get { return this.startDate; }
            set { this.startDate = value; }
        }

        public DateTime? EndDate
        {
            get { return this.endDate; }
            set { this.endDate = value; }
        }

        public bool StartDateSpecified
        {
            get { return this.startDateSpecified; }
            set { this.startDateSpecified = value; }
        }

        public bool EndDateSpecified
        {
            get { return this.endDateSpecified; }
            set { this.endDateSpecified = value; }
        }

        public sbyte? IsInsuranceExist
        {
            get { return this.isInsuranceExist; }
            set { this.isInsuranceExist = value; }
        }

        public bool IsInsuranceExistSpecified
        {
            get { return this.isInsuranceExistSpecified; }
            set { this.isInsuranceExistSpecified = value; }
        }

#endregion properties

#region constructors
        public MemberInsurance() { }

        public MemberInsurance(sbyte? code, sbyte? isInsuranceExist, DateTime? startDate, DateTime? endDate, bool codeSpecified, bool isInsuranceExistSpecified, bool startDateSpecified, bool endDateSpecified)
        {
            this.code                       = code;
            this.codeSpecified              = codeSpecified;
            this.isInsuranceExist           = isInsuranceExist;
            this.isInsuranceExistSpecified  = isInsuranceExistSpecified;
            this.endDate                    = endDate;
            this.endDateSpecified           = endDateSpecified;
            this.startDate                  = startDate;
            this.startDateSpecified         = startDateSpecified;
        }
#endregion constructors

#region class_factory
        public static MemberInsurance GetMemberInsurance(sbyte? code, sbyte? isInsuranceExist, DateTime? startDate, DateTime? endDate, bool codeSpecified, bool isInsuranceExistSpecified, bool startDateSpecified, bool endDateSpecified)
        {
            return new MemberInsurance
            {
                Code                        = code,
                CodeSpecified               = codeSpecified,
                IsInsuranceExist            = isInsuranceExist,
                IsInsuranceExistSpecified   = isInsuranceExistSpecified,
                EndDate                     = endDate,
                EndDateSpecified            = endDateSpecified,
                StartDate                   = startDate,
                StartDateSpecified          = startDateSpecified
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
