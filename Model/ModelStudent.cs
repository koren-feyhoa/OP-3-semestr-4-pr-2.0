using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ModelStudent:IModel
    {
        public List<Student> _students = new List<Student>();
        public List<Student> students { get { return _students; } }

        public event Action Changed;

        public void Add(Student student)
        {
            _students.Add(student);
            Changed?.Invoke();
        }

        public void Remove(Student student)
        {
            _students.Remove(student);
            Changed?.Invoke();
        }
    }
}
