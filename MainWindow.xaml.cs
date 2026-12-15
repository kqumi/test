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

namespace prak7var1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Car car = new Car();
        bool saved = false;

        public MainWindow()
        {
            InitializeComponent();
        }
        private void OpenWindow_Click(object sender, RoutedEventArgs e)
        {
            Variant1 window = new Variant1();
            window.Show();
        }

        class Car
        {
            // Свойства для хранения информации об автомобиле 
            public string Marka { get; set; }
            public string Model { get; set; }
            public int God { get; set; }
            public double Probeg { get; set; }
            public string Color { get; set; }
            public double Sost { get; set; } = 100; // Начальное состояние автомобиля в процентах

            public string Info() // Формирование информации об автомобиле
            {
                return "Марка: " + Marka +
                       "\nМодель: " + Model +
                       "\nГоды выпуска: " + God +
                       "\nПробег: " + Probeg.ToString("0.##") +
                       "\nЦвет: " + Color +
                       "\nСостояние: " + Sost.ToString("0.##") + "%";
            }

            public void Ezda(double km) // Изменение пробега автомобиля и его года выпуска
            {
                Probeg += km;
                if (Probeg > 100000)
                {
                    God += 1;
                }
            }

            public void Pokraska(string newColor) // Изменение цвета и марки автомобиля
            {
                Color = newColor;
                Probeg = Probeg - Probeg * 0.01;
                Marka = "Авто";
            }

            public void Reset() // Сброс автомобиля до заводских настроек
            {
                Marka = "Авто";
                Model = "седан";
                God = 2023;
                Probeg = 0;
                Color = "серебристый";
                Sost = 100;
            }

            public string Service(double km) // Выполнение обслуживания автомобиля
            {
                Probeg += km;
                Sost -= km * 0.5;
                if (Sost < 0)
                {
                    Sost = 0;
                }

                if (Probeg > 150000)
                {
                    return "Автомобиль нуждается в капитальном ремонте";
                }
                return "Обслуживание выполнено";
            }

            public void Moika() // Выполнение мойки автомобиля
            {
                Probeg -= 100;
                if (Probeg < 0)
                {
                    Probeg = 0;
                }

                Sost += 5;
                if (Sost > 100)
                {
                    Sost = 100;
                }
            }
        }

        void ShowError(string text) // Вывод ошибки ввода
        {
            MessageBox.Show(text, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        bool ReadNumber(TextBox box, string name, out double value) // Проверка корректности числа
        {
            if (!double.TryParse(box.Text, out value) || value < 0)
            {
                ShowError("Поле «" + name + "» должно содержать неотрицательное число.");
                return false;
            }
            return true;
        }

        bool CheckSaved() // Проверка сохранения данных автомобиля
        {
            if (!saved)
            {
                ShowError("Сначала заполните данные и нажмите «Сохранить данные автомобиля» или «Заводские настройки».");
                return false;
            }
            return true;
        }

        private void Button_Click(object sender, RoutedEventArgs e) // Проверка и сохранение данных
        {
            if (string.IsNullOrWhiteSpace(marka.Text) || string.IsNullOrWhiteSpace(model.Text) || string.IsNullOrWhiteSpace(color.Text))
            {
                ShowError("Заполните поля «Марка», «Модель» и «Цвет».");
                return;
            }

            int year;
            if (!int.TryParse(god.Text, out year) || year <= 0)
            {
                ShowError("Поле «Год выпуска» должно содержать целое положительное число.");
                return;
            }

            double km;
            if (!ReadNumber(probeg, "Пробег", out km))
            {
                return;
            }

            car.Marka = marka.Text;
            car.Model = model.Text;
            car.God = year;
            car.Probeg = km;
            car.Color = color.Text;
            saved = true;
            result.Text = "Данные автомобиля сохранены.";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) // Вывод данных об автомобиле
        {
            if (!CheckSaved())
            {
                return;
            }
            result.Text = car.Info();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e) // Поездка на указанное расстояние
        {
            double km;
            if (!CheckSaved() || !ReadNumber(newprobeg, "Доп. пробег", out km))
            {
                return;
            }
            car.Ezda(km);
            result.Text = car.Info();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e) // Покраска автомобиля
        {
            if (!CheckSaved())
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(newcolor.Text))
            {
                ShowError("Введите новый цвет.");
                return;
            }
            car.Pokraska(newcolor.Text);
            result.Text = car.Info();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e) // Сброс данных об автомобиле до заводских
        {
            car.Reset();
            saved = true;
            result.Text = car.Info();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e) // Обслуживание автомобиля
        {
            double km;
            if (!CheckSaved() || !ReadNumber(newprobeg, "Доп. пробег", out km))
            {
                return;
            }
            result.Text = car.Service(km) + "\n\n" + car.Info();
        }

        private void Button_Click_6(object sender, RoutedEventArgs e) // Мойка автомобиля
        {
            if (!CheckSaved())
            {
                return;
            }
            car.Moika();
            result.Text = car.Info();
        }
    }
}
