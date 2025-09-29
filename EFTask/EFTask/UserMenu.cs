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
        UserService userService = new UserService();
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
        public void CreateOrder(int userid,string password)
        {
            Console.Clear();
            ShowApps();
            Console.WriteLine(userService.GetById(userid).Balance);
            Console.WriteLine("Please enter Id of App Product you want to buy");
            string answer=Console.ReadLine();
            int num;
            bool result=int.TryParse(answer, out num);
            Order order = new Order
            {
                IsSuccesfull = false,
                UserId = userid,
                AppProductId = num,
                appProduct = productService.GetById(num),
                user=userService.GetById(userid),
            };
            orderService.Create(order);
            userService.GetById(userid).Orders.Add(order);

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
