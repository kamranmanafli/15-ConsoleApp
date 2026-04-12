using DomainLayer.Entities;
using RrepositoryLayer.Repositories.Implementation;
using ServiceLayer.Services.Interfaces;
namespace ServiceLayer.Services.Implementations
{
    public class GroupService : IGroupService
    {
        private GroupRepository _groupRepository;
        private int _count = 1;

        public GroupService()
        {
            _groupRepository = new GroupRepository();
        }
        public CourseGroup Create(CourseGroup courseGroup)
        {
            courseGroup.Id = _count;

            _groupRepository.Create(courseGroup);

            _count++;

            return courseGroup;
        }

        public void Delete(int id)
        {
            CourseGroup courseGroup = GetById(id);

            _groupRepository.Delete(courseGroup);
        }

        public List<CourseGroup> GetAll()
        {
            return _groupRepository.GetAll();
        }

        public CourseGroup GetById(int id)
        {
            CourseGroup courseGroup = _groupRepository.Get(l => l.Id == id);

            if (courseGroup is null) return null;

            return courseGroup;
        }

        public List<CourseGroup> Search(string name)
        {
            return _groupRepository.GetAll(l => l.Name.ToLower().Trim() == name.ToLower().Trim());
        }

        public CourseGroup Update(int id, CourseGroup courseGroup)
        {
            CourseGroup dbGroup = GetById(id);

            if (dbGroup is null) return null;

            courseGroup.Id = id;

            _groupRepository.Update(courseGroup);

            return GetById(id);
        }
    }
}
