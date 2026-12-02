using System;
using System.Windows.Forms;
namespace PizzaStudioDesign
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmPizzaOrder());
            // To preview Arabic instead: Application.Run(new frmPizzaOrderArabic());
        }
    }
}
