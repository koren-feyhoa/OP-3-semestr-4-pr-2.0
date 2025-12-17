using System;
using System.Collections.Generic;
using Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace View
{
    public interface IStudentView
    {
        event Action AddClicked;
        event Action RemoveClicked;

        string NameInput { get; }
        string GroupInput { get; }
        string SpecialtyInput { get; }
        Student SelectedStudent { get; }
        void ShowStudents(IEnumerable<Student> students);
    }
}
