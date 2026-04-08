using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace KPr15 {
    class Magic
    {
        //private static List<string> members_list = new List<string> { "case", "gpu", "ram", "powersupply", "cpu", "processorcooler", "storagedevice" };
        static public Dictionary<string, object> flatten_all(object part, Stack<Type> stack)
        {
            Type type = part.GetType();
            PropertyInfo[] members = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            Dictionary<string, object> ret = new Dictionary<string, object>();
            foreach (var member in members)
            {
                var value = member.GetValue(part, null);
                if (value == null)
                    continue;
                if (member.PropertyType.GetProperties(BindingFlags.Instance | BindingFlags.Public).Any(m => m.Name == "id"))
                {
                    if (!stack.Contains(member.PropertyType))
                    {
                        stack.Push(member.PropertyType);
                        var n = flatten_all(value, stack);
                        ret = ret.Concat(n).GroupBy(kv => kv.Key).ToDictionary(kv => kv.Key, kv => kv.First().Value);
                    }
                }
                else
                {
                    ret[type.BaseType.Name + "-" + member.Name] = value;
                }
            }
            return ret;
        }
        static private bool should_not_be_displayed_to_user(Type t)
        {
            return t != typeof(string) && t.GetInterfaces().Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>));
        }
        static public Dictionary<string, object> flatten(object part)
        {
            return flatten_all(part, new Stack<Type>()).Where(x => !should_not_be_displayed_to_user(x.Value.GetType())).ToDictionary(kv => kv.Key, kv => kv.Value);
        }
        static public Dictionary<string, object> flatten_compat(object part)
        {
            return flatten_all(part, new Stack<Type>())
                .Where(kv =>  should_not_be_displayed_to_user(kv.Value.GetType()))
                .Where(kv => !kv.Key.EndsWith("-basepart") && !kv.Key.StartsWith("basepart-"))
                .ToDictionary(kv => kv.Key, kv => kv.Value)
            ;
        }
    }
}
