using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace KPr15
{
    partial class basepart
    {
        public IDictionary<string, object> flatten()
        {
            return Magic.flatten(this);
        }
        public bool is_compatible_with(object y)
        {
            if (((basepart)y).id == this.id)
                return true;
            if (((basepart)y).parttypeid == this.parttypeid)
                return false;
            var comp1 = Magic.flatten_compat(this);
            var comp2 = Magic.flatten_compat(y);
            IList<string> in_both = (from x in comp1 where comp2.Keys.Contains(x.Key) && !x.Key.Contains("fandimension") /* ! */ select x.Key).ToList();
            if (((basepart)y).parttype.name == "case" && this.parttype.name == "motherboard")
                if (!((basepart)y).@case.boardformfactorcase.Select(x => x.formfactorid).Contains(this.motherboard.formfactorid))
                    return ((basepart)y).is_compatible_with(this);
            foreach (var k in in_both) {
                bool not_compat = true;
                foreach (var v1 in (comp1[k] as IEnumerable<object>))
                    if ((comp2[k] as IEnumerable<object>).Contains(v1))
                        not_compat = false;
                if (not_compat)
                    return false;
            }
            return true;
        }
    }
}
