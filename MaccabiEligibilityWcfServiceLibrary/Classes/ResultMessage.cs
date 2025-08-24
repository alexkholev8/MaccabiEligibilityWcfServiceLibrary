using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MaccabiEligibilityWcfServiceLibrary/*.Classes*/
{
    public partial class ResultMessage
    {
#region fields
        private int code;
        private string description;
        private string message;
#endregion fields

#region properties
        public int Code
        {
            get { return this.code; }
            set { this.code = value; }
        }

        public string Description
        {
            get { return this.description; } 
            set { this.description = value; }
        }

        public string Message
        {
            get { return this.message; }
            set { this.message = value; }
        }
#endregion properties

#region constructors
        public ResultMessage() { }

        public ResultMessage(int code, string description, string message)
        {
            this.code           = code;
            this.description    = description;
            this.message        = message;
        }
#endregion constructors

#region class_factory
        public static ResultMessage GetResultMessage(int code, string description, string message)
        {
            return new ResultMessage
            {
                Code        = code,
                Description = description,
                Message     =  message
            };
        }
#endregion class_factory

#region methods
#endregion methods
    }
}
