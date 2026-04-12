using _15_ConsoleApp.Controllers;
using _15_ConsoleApp.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ConsoleApp
{
    public class Program
    {

        static void Main(string[] args)
        {
            GroupController groupController = new();


            Helper.PrintConsole(ConsoleColor.Blue, "Select one option!");
            Helper.PrintConsole(ConsoleColor.Yellow, "1 - Create Group, 2 - Get Group, 3 - GetAll Groups, 4 - Delete Group, 5 - Update Group, 6 - Search Group");

            while (true)
            {
            selectOption: string selectOption = Console.ReadLine();

                int selectNumber;

                bool isSelectOption = int.TryParse(selectOption, out selectNumber);

                if (isSelectOption)
                {
                    switch (selectNumber)
                    {
                        case 1:
                            groupController.Create();
                            goto selectOption;
                        case 2:
                            groupController.GetById();
                            goto selectOption;
                        case 3:
                            groupController.GetAll();
                            goto selectOption;
                        case 4:
                            groupController.Delete();
                            goto selectOption;
                        case 5:
                            groupController.Update();
                            goto selectOption;
                        case 6:
                            groupController.Search();
                            goto selectOption;
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Add correct option type");
                    goto selectOption;
                }
            }

        }
    }
}
