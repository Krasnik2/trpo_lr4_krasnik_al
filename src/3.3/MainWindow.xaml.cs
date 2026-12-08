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

namespace SimpleWPFApp_krasnik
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

        private delegate void ProgressBarDelegate_krasnik(System.Windows.DependencyProperty dp, Object value);

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            double progress = 0;
            ProgressBarDelegate_krasnik updatePbDelegate =
                new ProgressBarDelegate_krasnik(progressBar1_krasnik.SetValue);
            do
            {
                progress++;
                Dispatcher.Invoke(updatePbDelegate,
                    System.Windows.Threading.DispatcherPriority.Background,
                    new object[] { ProgressBar.ValueProperty, progress });
                progressBar1_krasnik.Value = progress;
            }
            while (progressBar1_krasnik.Value != progressBar1_krasnik.Maximum);
            checkBox1_krasnik.IsEnabled = true;
        }
    }
}
