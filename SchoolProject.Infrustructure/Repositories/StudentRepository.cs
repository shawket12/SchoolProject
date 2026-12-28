using SchoolProject.Data.Entities;
using SchoolProject.Infrustructure.Absracts;
using SchoolProject.Infrustructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolProject.Infrustructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        #region Fields
        private readonly AppDbContext _context;

        #endregion
        #region Constructor
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }
        #endregion
        #region Handlers Functions
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.Include(x=>x.Department).ToListAsync();
        }

        #endregion
    }
}
