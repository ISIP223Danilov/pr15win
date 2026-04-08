using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace KPr15 {
    class NamesConverter: IValueConverter {
        public static NamesConverter instance = new NamesConverter();
        private readonly static Dictionary<string, string> displayed_names = new Dictionary<string, string> {
            { "manufacturer-name", "Производитель" },
        };
        public static string convert(string name) {
            if (displayed_names.ContainsKey(name))
                return displayed_names[name];
            return name;
        }
        public object Convert(object name_, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            if (name_ == null)
                return null;
            var name = name_ as string;
            return convert(name);
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            throw new NotSupportedException();
        }
    }
}
    