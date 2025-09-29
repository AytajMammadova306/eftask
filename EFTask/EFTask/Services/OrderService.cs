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
    internal class OrderService
    {
        public AppProductService productService = new();
        public UserService userService = new();
        public AppProductService appProductService = new();

        public void Create(Order order)
        {
            using (AppDbContext context = new())
            {
                if (userService.GetById(order.UserId).Balance < productService.GetById(order.AppProductId).Price)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Not Enough Balance");
                    Console.ResetColor();
                    return;
                }
                order.IsSuccesfull = true;
                userService.GetById(order.UserId).Balance -= productService.GetById(order.AppProductId).Price;
                context.Orders.Add(order);
                context.SaveChanges();
            }
        }
        public List<Order> GetAll()
        {
            using (AppDbContext context = new())
            {
                return context.Orders.ToList();
            }
        }

        public Order GetById(int id)
        {
            using (AppDbContext context = new())
            {
                return context.Orders.Include(o=>o.user).Include(o=>o.appProduct).FirstOrDefault(C => C.Id == id);
            }
        }

        public void Update(Order order)
        {
            using (AppDbContext context = new())
            {
                context.Orders.Update(order);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (AppDbContext context = new())
            {
                context.Orders.Remove(GetById(id));
            }
        }


    }
}
