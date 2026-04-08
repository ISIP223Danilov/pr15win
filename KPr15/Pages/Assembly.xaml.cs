using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KPr15 {
    /// <summary>
    /// Interaction logic for Assembly.xaml
    /// </summary>
    public partial class Assembly : Page {
        IList<basepart> source = new List<basepart>();
        public Assembly() {
            InitializeComponent();
            //cb_part_type.ItemsSource = (from x in App.db.parttype select x.name).ToList().Select(x => Names.get_name(x));
            cb_part_type.ItemsSource = App.db.parttype.ToList();
            recalc();
        }

        private void parts_list_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e) {
            var col_header = e.Column.Header.ToString();
            if (col_header.EndsWith("id") || col_header.EndsWith("-partassembly") || col_header.EndsWith("-image") || col_header == "parttype-name")
                e.Cancel = true;
            e.Column.Header = NamesConverter.convert(e.Column.Header.ToString());
        }

        private void cb_part_type_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            recalc();
        }
        private void recalc()
        {
            tb_current_ass.Text = App.current_ass.ToString();
            if (cb_part_type.SelectedItem == null)
                return;
            var part_type_id = (cb_part_type.SelectedItem as parttype).id;
            source = (from x in App.db.basepart where x.parttypeid == part_type_id select x).ToList()
                .Where(x => App.current_ass.is_compatible_with(x)).ToList();

            parts_list.SetBinding(ItemsControl.ItemsSourceProperty, new Binding
            {
                Source =
                source.Select(x => x.flatten()).ToDataTable()
            });
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (App.current_ass != null)
                App.current_ass.save();
            MainWindow.instance.navigate_home();
        }

        private void parts_list_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (parts_list.SelectedIndex == -1)
                return;
            basepart z = source[parts_list.SelectedIndex];
            if (App.current_ass.Contains(z))
                App.current_ass.Remove(z);
            else
                App.current_ass.Add(z);
            recalc();
        }

        private void parts_list_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
