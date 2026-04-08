using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPr15
{
    partial class assembly
    {
        public decimal cost { get {
            var r = from x in App.db.basepart join y in App.db.partassembly on x.id equals y.partid where y.assemblyid == id select x.price;
            return r.Count() == 0 ? 0 : r.Sum();
        } }
    }
}
