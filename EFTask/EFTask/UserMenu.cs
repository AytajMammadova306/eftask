using EFTask.DAL;
using EFTask.Models;
using EFTask.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTask
{
    internal class UserMenu
    {
        AppDbContext context = new();
        AppProductService productService = new AppProductService();
        OrderService orderService = new OrderService();
        public void ShowApps()
        {
            using (AppDbContext context = new())
            {
                foreach (AppProduct appProduct in context.AppProducts.ToList())
                {
                    Console.WriteLine(appProduct.Id+" "+appProduct.Name+" " + appProduct.Price);
                }
            }
        }
        public void CreateOrder()
        {
            Console.Clear();
            ShowApps();
            Console.WriteLine("Please enter Id of App Product you want to buy");
            string answer=Console.ReadLine();
            int num;
            bool result=int.TryParse(answer, out num);
            orderService.Create(orderService.GetById(num));
        }
        public void MyApps(User user)
        {
            foreach(AppProduct app in productService.GetAppProductsByUserId(user.Id))
            {
                Console.WriteLine(app.Id+" "+app.Name+app.Price);
            }
        }
    }
}
