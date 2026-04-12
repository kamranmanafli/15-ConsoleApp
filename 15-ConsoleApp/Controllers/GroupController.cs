using _15_ConsoleApp.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace _15_ConsoleApp.Controllers
{
    public class GroupController
    {
        GroupService _groupService = new();

        public void GroupCreate()
        {
            Helper.PrintConsole(ConsoleColor.Blue, "Add Group Name");

            string groupName = Console.ReadLine();

        SeatCount: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Room");

            string groupSeatCount = Console.ReadLine();

            int seatCount;

            bool isSeatCount = int.TryParse(groupSeatCount, out seatCount);
            if (isSeatCount)
            {
                CourseGroup courseGroup = new CourseGroup { Name = groupName, Room = seatCount };

                var result = _groupService.Create(courseGroup);

                Helper.PrintConsole(ConsoleColor.Green, $"Group Id : {courseGroup.Id}, Name : {courseGroup.Name}, Room : {courseGroup.Room}");

            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct seat count type");
                goto SeatCount;
            }
        }

        public void GetGroupById()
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

        public void GetGroupAll()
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

        public void DeleteGroup()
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

        public void SearchGroupByName()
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
        public void UpdateGroup()
        {
        GroupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id");

            string groupId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(groupId))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Update Operation Canceled!");
                goto GroupId;
            }

            int id;

            bool isGroupId = int.TryParse(groupId, out id);

            if (isGroupId)
            {
                var findGroup = _groupService.GetById(id);

                if (findGroup != null)
                {
                    Helper.PrintConsole(ConsoleColor.Blue, $"Current Name : {findGroup.Name}. Add Group new Name");

                    string groupNewName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(groupNewName))
                    {
                        groupNewName = findGroup.Name;
                    }


                SeatCount: Helper.PrintConsole(ConsoleColor.Blue, $"Current Room {findGroup.Room}. Add Group new Room");

                    string groupNewRoom = Console.ReadLine();

                    int room = findGroup.Room;

                    if (!string.IsNullOrWhiteSpace(groupNewRoom))
                    {
                        bool isRoom = int.TryParse((groupNewRoom), out room);

                        if (!isRoom)
                        {
                            Helper.PrintConsole(ConsoleColor.Red, "Add Correct Seat Count Type!");
                            goto SeatCount;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(groupNewName))
                    {
                        groupNewName = findGroup.Name;
                    }

                    CourseGroup courseGroup = new CourseGroup { Name = groupNewName, Room = room };

                    var updateGroup = _groupService.Update(id, courseGroup);

                    if (updateGroup is null)
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Group not updated, please try again!");
                        goto GroupId;
                    }
                    else
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Group ID: {updateGroup.Id}. Group New Name : {updateGroup.Name}, Group Room {updateGroup.Room}. ");


                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Group not Found!");
                    goto GroupId;
                }

            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Group ID");
                goto GroupId;
            }

        }
    }
}

