using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE
{
    public partial class basepart_
    {
        public string chotakoe { get
            {
                if (cpu_ != null) return "cpu";
                if (gpu_ != null) return "gpu";
                if (motherboard_ != null) return "motherboard";
                if (ram_ != null) return "ram";
                if (powersupply_ != null) return "powersupply";
                if (case_ != null) return "case";
                if (processorcooler_ != null) return "processorcooler";
                if (storagedevice_ != null) return "storagedevice";
                return null;
            } 
        }
    }
}
