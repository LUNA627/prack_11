using Microsoft.Win32;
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
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace prack_11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    [INotifyPropertyChanged]
    public partial class MainWindow : Window
    {
        [ObservableProperty]
        private string noteText = "";

        [ObservableProperty]
        private bool isDeleteProbel;

        [ObservableProperty]
        private bool isAddDate;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "(*.txt)|*.txt";
            
            if (ofd.ShowDialog() == true)
            {
                NoteText = File.ReadAllText(ofd.FileName);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "(*.txt)|*.txt";

            if (sfd.ShowDialog() == true)
            {
                NoteSaveFacade noteSaveFacade = new NoteSaveFacade();
                noteSaveFacade.Save(NoteText, sfd.FileName, isDeleteProbel, isAddDate);
            }

        }
    }
}