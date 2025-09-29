using EFTask.DAL;
using EFTask.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask.Services
{
    internal class AppProductService
    {
        public void Create(AppProduct appProduct)
        {
            using (AppDbContext context = new())
            {
                context.AppProducts.Add(appProduct);
                context.SaveChanges();
            }
        }
        public List<AppProduct> GetAll()
        {
            using (AppDbContext context = new())
            {
                return context.AppProducts.ToList();
            }
        }

        public AppProduct GetById(int id)
        {
            using (AppDbContext context = new())
            {
                return context.AppProducts.FirstOrDefault(a => a.Id == id);
            }
        }

        public void Update(AppProduct appProduct)
        {
            using (AppDbContext context = new())
            {
                context.AppProducts.Update(appProduct);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (AppDbContext context = new())
            {
                context.AppProducts.Remove(GetById(id));
                context.SaveChanges();
            }
        }

        public List<AppProduct> GetAppProductsByUserId(int id)
        {
            List<AppProduct> final = new();
            using (AppDbContext context = new())
            {
                foreach (List<Order> orders in context.Users.Where(u => u.Id == id).Select(u => u.Orders))
                {
                    foreach(Order order in orders)
                    {
                        final.Add(GetById(order.AppProductId));
                    }
                }
            }

            return final;
        }


    }
}
