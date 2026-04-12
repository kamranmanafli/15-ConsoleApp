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

            if (isGroupId)
            {
                CourseGroup courseGroup = _groupService.GetById(id);

                if (courseGroup != null)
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

        public void GetAll()
        {
            List<CourseGroup> courseGroups = _groupService.GetAll();

            if (courseGroups.Count != 0)
            {
                foreach (var courseGroup in courseGroups)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {courseGroup.Id}, Name : {courseGroup.Name}, Room : {courseGroup.Room}");

                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please Add Groups!");

            }
        }

        public void Delete()
        {
        GroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id");

            string groupId = Console.ReadLine();

            int id;

            bool isGroupId = int.TryParse(groupId, out id);

            if (isGroupId)
            { 
                CourseGroup courseGroup = _groupService.GetById(id);

                if (courseGroup != null)
                {
                    _groupService.Delete(id);
                    Helper.PrintConsole(ConsoleColor.Green, $"{courseGroup.Name} deleted successfully!");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Group  not Found!");
                    goto GroupId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add Correct Group Id Type");

            }
        }

        public void Search()
        {
            Helper.PrintConsole(ConsoleColor.Blue, "Add Group Search Text");

            string searchGroupName = Console.ReadLine();

            List<CourseGroup> courseGroups = _groupService.Search(searchGroupName);

            if (courseGroups.Count != 0)
            {
                foreach (var courseGroup in courseGroups)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {courseGroup.Id}, Name : {courseGroup.Name}, Room : {courseGroup.Room}");

                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Group not Found!");

            }



        }
        public void Update()
        {

        }
    }

}

