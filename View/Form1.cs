using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class Form1 : Form, IStudentView
    {
        public Form1()
        {
            InitializeComponent();
            listView1.FullRowSelect = true;
            listView1.Columns.Add("Имя",150);
            listView1.Columns.Add("Группа",150);
            listView1.Columns.Add("Специальность",150);
            
        }

        public string NameInput => textBox1.Text;

        public string GroupInput => textBox2.Text;

        public string SpecialtyInput => textBox3.Text;

        public Student SelectedStudent
        => listView1.SelectedItems.Count > 0
           ? listView1.SelectedItems[0].Tag as Student
           : null;

        public event Action AddClicked;
        public event Action RemoveClicked;

        public void ShowStudents(IEnumerable<Student> students)
        {
            listView1.Items.Clear();

            foreach (var s in students)
            {
                var item = new ListViewItem(s.Name);
                item.SubItems.Add(s.Group);
                item.SubItems.Add(s.Speciality);
                item.Tag = s; 

                listView1.Items.Add(item);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddClicked?.Invoke();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RemoveClicked?.Invoke();
        }
    }
}
