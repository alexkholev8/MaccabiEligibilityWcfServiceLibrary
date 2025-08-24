using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class Deductible
    {
#region fields
        private decimal? amount;
        private bool amountSpecified;
        private string deductibleReferenceCode;
#endregion fields

#region properties
        public bool AmountSpecified
        {
            get { return this.amountSpecified; } 
            set { this.amountSpecified = value; }
        }

        public decimal? Amount
        {
            get { return this.amount; }
            set { this.amount = value; }
        }

        public string DeductibleReferenceCode
        {
            get { return this.deductibleReferenceCode; }
            set { this.deductibleReferenceCode = value; }
        }
#endregion properties

#region constructors
        public Deductible() { }

        public Deductible(decimal? amount, bool amountSpecified, string deductibleReferenceCode)
        {
            this.amount                     = amount;
            this.amountSpecified            = amountSpecified;
            this.deductibleReferenceCode    = deductibleReferenceCode;
        }
#endregion constructors

#region class_factory
        public static Deductible GetDeductible(decimal? amount, bool amountSpecified, string deductibleReferenceCode)
        {
            return new Deductible
            {
                Amount                  = amount,
                AmountSpecified         = amountSpecified,
                DeductibleReferenceCode = deductibleReferenceCode
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
