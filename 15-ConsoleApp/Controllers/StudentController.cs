using _15_ConsoleApp.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_ConsoleApp.Controllers
{
    public class StudentController
    {
        StudentService _studentService = new();
        GroupService _groupService = new();
        public void CreateStudent()
        {
        groupId: Helper.PrintConsole(ConsoleColor.Blue, "Add Group ID");

            string groupId = Console.ReadLine();

            int id;

            bool isGroupId = int.TryParse(groupId, out id);

            if (isGroupId)
            {
                var findGroup = _groupService.GetById(id);

                if (findGroup is null)
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Group not Found!");
                    goto groupId;
                }

                Helper.PrintConsole(ConsoleColor.Blue, "Add Student Name!");

                string studentName = Console.ReadLine();

                Helper.PrintConsole(ConsoleColor.Blue, "Add Student author name!");

                string authorName = Console.ReadLine();

                Student student = new Student { Name = studentName, Surname = authorName };

                var result = _studentService.Create(id, student);
                if(result != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Student Id : {student.Id}, Name : {student.Name}, Surname : {student.Surname}, Age : {student.Age}");

                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student not created");

                }

            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add Correct Group name!");
                goto groupId;

            }
        }
    }
}
