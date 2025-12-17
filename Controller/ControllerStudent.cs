using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using View;

namespace Controller
{
    public class ControllerStudent
    {
        private IModel _model;
        private IStudentView _view;

        public ControllerStudent(IModel model, IStudentView view)
        {
            _model = model;
            _view = view;

            _view.AddClicked += OnAddClicked;
            _view.RemoveClicked += OnRemoveClicked;
            _model.Changed += OnModelChanged;

            OnModelChanged();
        }
        private void OnAddClicked()
        {
            var name = _view.NameInput;
            var group = _view.GroupInput;
            var specialty = _view.SpecialtyInput;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(group) ||
                string.IsNullOrWhiteSpace(specialty))
                return;

            var student = new Student(name.Trim(), group.Trim(), specialty.Trim());

            if (_model.students.Any(s =>
                    s.Name == student.Name &&
                    s.Group == student.Group &&
                    s.Speciality == student.Speciality))
                return;

            _model.Add(student);
        }
        private void OnRemoveClicked()
        {
            var student = _view.SelectedStudent;
            if (student != null)
                _model.Remove(student);
        }

        private void OnModelChanged()
        {
            _view.ShowStudents(_model.students);
        }
    }
}
