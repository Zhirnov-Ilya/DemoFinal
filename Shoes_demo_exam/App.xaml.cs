using System.Configuration;
using System.Data;
using System.Windows;
using Shoes_demo_exam.Models;

namespace Shoes_demo_exam
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static User? CurrentUser { get; set; }
    }

}
