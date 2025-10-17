using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Model;

namespace BLL
{
    public class FacultyService
    {
        public List<Faculty> GetAll()
        {
            using (var context = new DAL.Model.StudentModel())
            {
                return context.Faculties.ToList();
            }
        }
    }
}
