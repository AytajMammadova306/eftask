using EFTask.DAL;
using EFTask.Models;
using EFTask.Services;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;

namespace EFTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CompanyService comp = new CompanyService();
            //comp.Create(new Company
            //{
            //    OwnerId = 1,
            //    Name="Test",
            //});
            //comp.Create(new Company
            //{
            //    OwnerId = 2,
            //    Name="Test2",
            //});
            //AppProductService productService = new AppProductService();
            //productService.Create(new AppProduct
            //{
            //    CompanyId=1,
            //    Description="sour and sweer",
            //    Price=900,
            //    Name="Pear"
            //});
            //productService.Create(new AppProduct
            //{
            //    CompanyId=1,
            //    Description="very sweet",
            //    Price=10,
            //    Name="apple"
            //});
            //productService.Create(new AppProduct
            //{
            //    CompanyId=2,
            //    Description="sour",
            //    Price=8,
            //    Name="apple2"
            //});



            UserMenu userMenu = new UserMenu();
            UserService userService = new UserService();
            int answer;
            bool result;
            do
            {
                Console.WriteLine("----AppStore----");
                Console.WriteLine("1.Register\n2.Login\n\n");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("0.Exit\n");
                Console.ResetColor();
                Console.Write("Your choice:");
                string str = Console.ReadLine();
                Console.Clear();
                result = int.TryParse(str, out answer);

                switch (answer)
                {
                    case 1:
                        string user;
                        do
                        {
                            Console.WriteLine("Please write Username");
                            Console.Write("Username:");
                            user = Console.ReadLine();
                            Console.Clear();
                            if (user == "0")
                            {
                                Console.WriteLine("Sorry, your username can not be \"0\"");
                            }
                        } while (string.IsNullOrEmpty(user.Trim())||user=="0"|| string.IsNullOrEmpty(user));
                        string password;
                        do
                        {
                            Console.WriteLine("Please write Password");
                            Console.Write("Password:");
                            password = Console.ReadLine();
                            Console.Clear();
                        } while (string.IsNullOrEmpty(password.Trim())|| string.IsNullOrEmpty(password));
                        userService.Create(new Models.User
                        {
                            UserName = user,
                            Password = password,
                            Balance = 1000,
                        });
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"User {user} Registered succesfully");
                        Console.ResetColor();
                        continue ;
                    case 2:
                        string answr;
                        do
                        {
                            Console.Clear();
                            Console.WriteLine("Enter username to LogIn or 0 to Exit");
                            answr= Console.ReadLine();
                            if (answr == "0")
                            {
                                Console.Clear();
                                break;
                            }
                            Console.Clear();
                        } while (answr.IsNullOrEmpty() || string.IsNullOrEmpty(answr.Trim()));
                        if (answr == "0") break;
                        string psswrd;
                        do
                        {
                            Console.WriteLine("Enter Password to LogIn or 0 to Exit");
                            psswrd = Console.ReadLine();
                            Console.Clear();
                        } while (string.IsNullOrEmpty(psswrd)|| string.IsNullOrEmpty(psswrd.Trim()));
                        if (psswrd == "0") break;
                        using (AppDbContext appdb = new())
                        {
                            int count=0;
                            foreach (User user1 in appdb.Users.ToList())
                            {
                                if (user1.UserName == answr && user1.Password==psswrd)
                                {
                                    bool result1;
                                    int num;
                                    do
                                    {
                                        Console.WriteLine("1.Show All Products\n2.Order\n3.My Apps\n\n");
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("0.Exit");
                                        Console.ResetColor();
                                        string choice = Console.ReadLine();
                                        Console.Clear();
                                        result1=int.TryParse(choice, out num);
                                        switch (num)
                                        {
                                            case 1:
                                                userMenu.ShowApps();
                                                Console.ReadKey();
                                                Console.Clear();
                                                break;
                                            case 2:
                                                userMenu.CreateOrder(user1.Id,psswrd);
                                                Console.ForegroundColor = ConsoleColor.Green;
                                                Console.Clear();
                                                Console.WriteLine("Order Created");
                                                Console.ResetColor();
                                                break;
                                            case 3:
                                                userMenu.MyApps(user1);
                                                Console.ReadKey();
                                                Console.Clear();
                                                break;
                                        }

                                    } while (!(result1==true &&num==0));




                                    count++;
                                }
                            }
                            if (count == 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Not Found");
                                Console.ResetColor();
                            }
                        }
                        continue;
                    case 0:
                        if (result == true && answer == 0){
                            Console.WriteLine("Program Ended");
                        }
                        else Console.WriteLine("Wrong input");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Wrong input\n");
                        Console.ResetColor();
                        break;

                }
            } while(!(answer==0&& result));
        }
    }
}
