using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPr15
{
    public class Assemblyww: HashSet<basepart>//, IDisposable
    {
        int ass_id;
        public void save()
        {
            foreach (var part in (from x in App.db.partassembly where x.assemblyid == ass_id select x))
                App.db.partassembly.Remove(part);
            foreach (var part in this)
            {
                App.db.partassembly.Add(new partassembly { assemblyid = ass_id, partid = part.id });
            }
            App.db.SaveChanges();
        }
        public Assemblyww(int id)
        : base((from x in App.db.basepart join y in App.db.partassembly on x.id equals y.partid where y.assemblyid == id select x).ToHashSet()) {
            ass_id = id;
        }
        public bool is_compatible_with(basepart part)
        {
            foreach (basepart part2 in this)
                if (!part2.is_compatible_with(part))
                    return false;
            return true;
        }
        public override string ToString()
        {
            return String.Join(", ", this.Select(x => x.name));
        }
    }
}
