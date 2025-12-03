using System;
// using System.Windows.Forms; // Bunu siliyoruz, kafa karıştırmasın.

namespace MLimagemathprocess
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Başına 'System.Windows.Forms' ekleyerek adresi tam veriyoruz
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            // Form1'i başlatıyoruz
            System.Windows.Forms.Application.Run(new Form1());
        }
    }
}