using System;
using System.Collections.Generic;
using System.Data.Entity;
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

    public partial class Assemblies : Page {
        private void reload()
        {
            assemblies_list.ItemsSource = App.db.assembly.ToList();
        }
        public Assemblies() {
            InitializeComponent();
            reload();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            assembly ass = new assembly { name = tb_name.Text, author = tb_author.Text };
            App.db.assembly.Add(ass);
            App.db.SaveChanges();
            reload();
        }

        private void assemblies_list_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            object c = assemblies_list.SelectedItem;
            if (c ==  null)
                return;
            App.current_ass = new Assemblyww((c as assembly).id);
            MainWindow.instance.the_frame.Navigate(new Assembly());
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = assemblies_list.SelectedItem as assembly;
           

            
            if (selectedItem == null)
            {
                MessageBox.Show("Пожалуйста, сначала выберите сборку в списке!");
                return; 
            }

            if (MessageBox.Show($"Удалить сборку {selectedItem.name}?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    
                    var linkedParts = App.db.partassembly.Where(p => p.assemblyid == selectedItem.id).ToList();

                    
                    foreach (var part in linkedParts)
                    {
                        App.db.partassembly.Remove(part);
                    }


                   
                    App.db.assembly.Remove(selectedItem);

                
                    App.db.SaveChanges();

                    reload();
                    MessageBox.Show("Сборка и связанные детали удалены.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }

        }

        private void assemblies_list_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
           
        }

    }
}
namespace KPr15
{
    using System.Linq;

    
    public partial class assembly
    {
        public string ComponentList
        {
            get
            {
               
                if (this.partassembly == null || !this.partassembly.Any())
                    return "Нет комплектующих";

                var names = this.partassembly
                    .Select(pa => pa.basepart.name)
                    .ToList();

                return string.Join(", ", names);
            }
        }
    }
}
