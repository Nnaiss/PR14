using System;
using System.Collections.Generic;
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

namespace PR14
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Привет человек");
        }
        private void coin(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            int coin = random.Next(1, 3);

            if (coin == 1)
            {
                MessageBox.Show("Орел!");

            }
            else
            {
                MessageBox.Show("Решка!");

            }


        }
    }
}
