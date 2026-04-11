using _15_ConsoleApp.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace _15_ConsoleApp.Controllers
{
    public class GroupController
    {
        GroupService _groupService = new();
         
        public void Create()
        {
            Helper.PrintConsole(ConsoleColor.Blue, "Add Group Name");

            string groupName = Console.ReadLine();

        SeatCount: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Room");

            string groupSeatCount = Console.ReadLine();

            int seatCount;

            bool isSeatCount = int.TryParse(groupSeatCount, out seatCount);
            if (isSeatCount)
            {
                CourseGroup courseGroup = new CourseGroup { Name = groupName, Room = groupSeatCount };

                var result = _groupService.Create(courseGroup);

                Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {courseGroup.Id}, Name : {courseGroup.Name}, Room : {courseGroup.Room}");

            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct seat count type");
                goto SeatCount;
            }
        }

        public void GetById()
        {
        GroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id");

            string groupId = Console.ReadLine();

            int id;

            bool isGroupId = int.TryParse(groupId, out id);

            if(isGroupId)
            {
                CourseGroup courseGroup = _groupService.GetById(id);

                if(courseGroup != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {courseGroup.Id}, Name : {courseGroup.Name}, Room : {courseGroup.Room}");

                }
                else
                {
                Helper.PrintConsole(ConsoleColor.Red, "Group not Found!");
                    goto GroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add Correct Group Id Type");
                goto GroupId;
            }

        }
    }
}
