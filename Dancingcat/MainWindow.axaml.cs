using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using System;

namespace Dancingcat
{
    public partial class MainWindow : Window
    {
        public int CatNumber = 0;
        private object source;

        public MainWindow() { InitializeComponent(); }

        

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            CatNumber++;

            if (CatNumber > 2)
                CatNumber = 0;



            
            string[] imagePath = ["Assets/Dancing1.JPG", "Assets/Dancing2.JPG" , "Assets/Dancing3.JPG"] ;


            Dancingcat.Source = new Bitmap(imagePath[CatNumber]);
        }
    }
}
