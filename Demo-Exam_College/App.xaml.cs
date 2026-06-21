using System.Configuration;
using System.Data;
using System.Windows;
using ShoesShop.Models;

namespace ShoesShop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static User? CurrentUser { get; set; }
    }

}
