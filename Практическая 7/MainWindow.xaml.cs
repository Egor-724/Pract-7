using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Shapes;

namespace Практическая_7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Сравнение двух фигур по площади.
        /// </summary>
        private void btnCompare_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем ввод
            if (double.TryParse(tbWidth.Text, out double width) &&
                double.TryParse(tbHeight.Text, out double height) &&
                double.TryParse(tbRadius.Text, out double radius))
            {
                MyRectangle rect = new MyRectangle(width, height);
                Circle circle = new Circle(radius);

                // Выводим информацию о фигурах
                lblResult.Text = rect.GetInfo() + "\n" + circle.GetInfo() + "\n\n";

                // Сравниваем площади
                if (rect.GetArea() > circle.GetArea())
                    lblResult.Text += " Прямоугольник больше по площади.";
                else if (rect.GetArea() < circle.GetArea())
                    lblResult.Text += " Круг больше по площади.";
                else
                    lblResult.Text += " Фигуры равны по площади.";
            }
            else
            {
                MessageBox.Show("Введите корректные числа!", "Ошибка");
            }
        }

        /// <summary>
        /// Демонстрация клонирования объектов.
        /// </summary>
        private void btnprClone_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(tbWidth.Text, out double width) &&
                double.TryParse(tbHeight.Text, out double height))
            {
                MyRectangle original = new MyRectangle(width, height);
                MyRectangle clone = (MyRectangle)original.Clone();

                lblResult.Text = "Оригинал: " + original.GetInfo() + "\n" +
                                 "Клон: " + clone.GetInfo();
            }
            else
            {
                MessageBox.Show("Введите корректные числа для прямоугольника!", "Ошибка");
            }
        }

        /// <summary>
        /// Кнопка "О программе".
        /// </summary>
        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Практическая работа №7\n Анисимов Егор");

        }

        /// <summary>
        /// Выход из программы.
        /// </summary>
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Очистка
        /// </summary>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbWidth.Clear();
            tbHeight.Clear();
            tbRadius.Clear();
            lblResult.Text = "Результат будет здесь";


        }

        private void btnrClone_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(tbRadius.Text, out double radius))
            {
                Circle original = new Circle(radius);
                Circle clone = (Circle)original.Clone();

                lblResult.Text = "Оригинал: " + original.GetInfo() + "\n" +
                                 "Клон: " + clone.GetInfo();
            }
            else
            {
                MessageBox.Show("Введите корректное число для радиуса!", "Ошибка");
            }

        }
    }
}
