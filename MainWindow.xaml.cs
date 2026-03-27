using System.Diagnostics;
using System.Windows;

namespace my_app;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenKoder_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://koder.com",
            UseShellExecute = true
        });
    }
}
