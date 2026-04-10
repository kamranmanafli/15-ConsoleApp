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
            GroupService _groupService = new();


            Helper.PrintConsole(ConsoleColor.Blue, "Select one option!");
            Helper.PrintConsole(ConsoleColor.Yellow, "1 - Create Group, 2 - Get Group, 3 - GetAll Groups, 4 - Delete Group, 5 - Update Group");

            while (true)
            {
                string selectOption = Console.ReadLine();

                int selectNumber;

                bool isSelectOption = int.TryParse(selectOption, out selectNumber);

                if (isSelectOption)
                {
                    switch (selectNumber)
                    {
                        case 1:
                        selectOption: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Name");

                            string groupName = Console.ReadLine();

                        SeatCount: Helper.PrintConsole(ConsoleColor.Blue, "Add Group SeatCount");

                            string groupSeatCount = Console.ReadLine();

                            int seatCount;

                            bool isSeatCount = int.TryParse(groupSeatCount, out seatCount);
                            if (isSeatCount)
                            {
                                CourseGroup courseGroup = new CourseGroup { Name = groupName, Room = groupSeatCount };

                                var result = _groupService.Create(courseGroup);

                                Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {courseGroup.Id}, Name : {courseGroup.Name}, Room : {courseGroup.Room}");
                                goto selectOption;

                            }
                            else
                            {
                                Helper.PrintConsole(ConsoleColor.Red, "Add correct seat count type");
                                goto SeatCount;
                            }
                            break;
                    }
                }
            }

        }
    }
}
