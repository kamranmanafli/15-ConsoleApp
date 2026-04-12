using DomainLayer.Entities;
using RrepositoryLayer.Repositories.Implementation;
using ServiceLayer.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ServiceLayer.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private GroupRepository _groupRepository;
        private StudentRepository _studentRepository;
        private int _count = 1;

        public StudentService()
        {
            _groupRepository = new GroupRepository();
            _studentRepository = new StudentRepository();
        }
        public Student Create(int groupId, Student student)
        {
            var courseGroup = _groupRepository.Get(g => g.Id == groupId);

            if (courseGroup is null) return null;

            student.Id = _count;

            student.Group = courseGroup;

            _count++;
            return student;


        }
    }
}
