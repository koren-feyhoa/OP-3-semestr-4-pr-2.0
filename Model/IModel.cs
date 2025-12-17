using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface IModel
    {
        event Action Changed;
        void Add(Student student);
        void Remove(Student student);
        List<Student> students { get; }
    }
}
