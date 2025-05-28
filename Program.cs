using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MaterialIdUpdate_FrameWork
{
   
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SelectFileAndMaterial selectFileAndMaterial = new SelectFileAndMaterial();
            selectFileAndMaterial.ShowDialog();
        }
    }
}
