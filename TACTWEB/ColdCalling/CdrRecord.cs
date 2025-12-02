using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;

namespace TACT.WEB.ColdCalling
{

    public class CdrResult
    {
        public string status { get; set; }
        public List<CdrRecord> result { get; set; }
    }

    public class CdrRecord
    {
        public string caller { get; set; }
        public string called { get; set; }
        public string Source { get; set; }
        public string destination { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public int duration { get; set; } // Duration in seconds
        public string hangup_cause { get; set; }
        public string hangup_by { get; set; }
        public string codec { get; set; }

        public string record_id { get; set; }
        public string start_epoch_time { get; set; }
    }
}
