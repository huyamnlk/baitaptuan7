using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model;

namespace BLL
{
    public class MajorService
    {
        public List<Major> GetAllByFaculty(int facultyID)
        {
            using (var context = new StudentModel())
            {
                return context.Majors.Where(m => m.FacultyID == facultyID).ToList();
            }
        }
    }
}