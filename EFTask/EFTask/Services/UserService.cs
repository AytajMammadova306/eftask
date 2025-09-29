using EFTask.DAL;
using EFTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.Services
{
    internal class UserService
    {
        public void Create(User user)
        {
            using (AppDbContext context = new())
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
        } 
        public List<User> GetAll()
        {
            using (AppDbContext context = new())
            {
                return context.Users.ToList();
            }
        }
        
        public User GetById(int id)
        {
            using (AppDbContext context = new())
            {
                return context.Users.FirstOrDefault(u => u.Id == id);
            }
        }

        public void Update(User user)
        {
            using (AppDbContext context = new())
            {
                context.Users.Update(user);
                context.SaveChanges() ;
            }
        }

        public void Delete(int id)
        {
            using (AppDbContext context = new())
            {
                context.Users.Remove(GetById(id));
                context.SaveChanges();
            }
        }




    }
}
