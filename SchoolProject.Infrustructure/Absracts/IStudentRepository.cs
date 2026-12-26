using SchoolProject.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolProject.Infrustructure.Absracts
{
    public interface IStudentRepository
    {   
        public Task<List<Student>> GetAllStudentsAsync();
    }
}
