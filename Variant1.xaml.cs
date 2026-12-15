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
using System.Windows.Shapes;

namespace prak7var1
{
    /// <summary>
    /// Логика взаимодействия для Variant1.xaml
    /// </summary>
    public partial class Variant1 : Window
    {
        public Variant1()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int number;

            if (!int.TryParse(chislo.Text, out number) || number < 10 || number > 99)
            {
                MessageBox.Show("Введите двузначное число.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (number / 10 == 8 || number % 10 == 8)
            {
                result.Text = "Цифра 8 присутствует в записи числа.";
            }
            else
            {
                result.Text = "Цифра 8 отсутствует в записи числа.";
            }
        }
    }
}
