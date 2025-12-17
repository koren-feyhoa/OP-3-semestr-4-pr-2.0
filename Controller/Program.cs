using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using View;

namespace Controller
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IModel model = new ModelStudent();
            Form1 studentView = new Form1();
            ControllerStudent controllerStudent = new ControllerStudent(model, studentView);
            Application.Run(studentView);
        }
    }
}
