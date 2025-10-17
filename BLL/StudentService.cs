using DAL.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            using (var context = new StudentModel())
            {
                return context.Students
                    .Include(s => s.Faculty)
                    .Include(s => s.Major)
                    .ToList();
            }

        }
        public List<Student> GetAllHasNoMajor()
        {
            using (var context = new StudentModel())
            {
                return context.Students
                    .Include(s => s.Faculty)
                    .Include(s => s.Major)
                    .Where(s => s.MajorID == null)
                    .ToList();
            }
        }
        public List<Student> GetAllHasNoMajor(int facultyID)
        {
            using (var context = new StudentModel())
            {
                return context.Students
                    .Include(s => s.Faculty)
                    .Include(s => s.Major)
                    .Where(s => s.MajorID == null && s.FacultyID == facultyID)
                    .ToList();
            }
        }
        public Student FindById(string studentID)
        {
            using (var context = new StudentModel())
            {
                return context.Students
                    .Include(s => s.Faculty)
                    .Include(s => s.Major)
                    .SingleOrDefault(s => s.StudentID == studentID);
            }
        }
        public void InsertUpdate(Student s)
        {
            StudentModel context = new StudentModel();
            context.Students.AddOrUpdate(s);
            context.SaveChanges();
        }
        public void DeleteById(string studentID)
        {
            using (var context = new StudentModel())
            {
                var student = context.Students.Find(studentID);
                if (student != null)
                {
                    context.Students.Remove(student);
                    context.SaveChanges();
                }
            }
        }
    }
}