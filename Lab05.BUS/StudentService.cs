using Lab05.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Migrations;

namespace Lab05.BUS
{
    public class StudentService
    {
        public List<Student> GetAll()
        {
            using (var context = new StudentModel())
            {
                return context.Students.Include("Faculty").Include("Major").ToList();
            }
        }

        public List<Student> GetAllHasNoMajor()
        {
            using (var context = new StudentModel())
            {
                return context.Students.Where(p => p.FacultyID == null).ToList();
            }
        }

        public List<Student> GetAllHasNoMajor(int facultyID)
        {
            using (var context = new StudentModel())
            {
                return context.Students.Where(p => p.FacultyID == facultyID).ToList();
            }
        }

        public Student FindById(string studentId)
        {
            using (var context = new StudentModel())
            {
                return context.Students.FirstOrDefault(p => p.StudentID == studentId);
            }
        }

        public void InsertOrUpdate(Student s)
        {
            using (var context = new StudentModel())
            {
                // Hàm này tự động kiểm tra: nếu ID có rồi thì Update, chưa có thì Insert
                context.Students.AddOrUpdate(s);
                context.SaveChanges();
            }
        }

        public void Delete(string studentID)
        {
            using (var context = new StudentModel())
            {
                var student = context.Students.FirstOrDefault(p => p.StudentID == studentID);
                if (student != null)
                {
                    context.Students.Remove(student);
                    context.SaveChanges();
                }
            }
        }
    }
}
