using EFTask.DAL;
using EFTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.Services
{
    internal class CompanyService
    {
        public void Create(Company company)
        {
            using (AppDbContext context = new())
            {
                context.Companies.Add(company);
                context.SaveChanges();
            }
        }
        public List<Company> GetAll()
        {
            using (AppDbContext context = new())
            {
                return context.Companies.ToList();
            }
        }

        public Company GetById(int id)
        {
            using (AppDbContext context = new())
            {
                return context.Companies.FirstOrDefault(C => C.Id == id);
            }
        }

        public void Update(Company company)
        {
            using (AppDbContext context = new())
            {
                context.Companies.Update(company);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (AppDbContext context = new())
            {
                context.Companies.Remove(GetById(id));
                context.SaveChanges();
            }
        }


    }
}
