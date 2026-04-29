using System;
using System.Windows.Forms;

namespace ZineErreserba
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DatuBasea.Hasieratu();
                Application.Run(new LeihoNagusia());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Errorea aplikazioa abiaraztean:\n\n" + ex.Message,
                    "ZineErreserba",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
