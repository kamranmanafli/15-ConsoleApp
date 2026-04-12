using DomainLayer.Entities;
using RrepositoryLayer.Data;
using RrepositoryLayer.Exceptions;
using RrepositoryLayer.Repositories.Interfaces;


namespace RrepositoryLayer.Repositories.Implementation
{
    public class GroupRepository : IRepository<CourseGroup>
    {
        public void Create(CourseGroup data)
        {
            try
            {
                if (data is null) throw new NotFoundException("Data not found!");
                AppDbContext<CourseGroup>.datas.Add(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            } 
        }

        public void Delete(CourseGroup data)
        {
            AppDbContext<CourseGroup>.datas.Remove(data);
        }

        public CourseGroup Get(Predicate<CourseGroup> predicate)
        {
            return predicate != null ? AppDbContext<CourseGroup>.datas.Find(predicate) : null;
        }

        public List<CourseGroup> GetAll(Predicate<CourseGroup> predicate = null)
        {
            return predicate != null ? AppDbContext<CourseGroup>.datas.FindAll(predicate) : AppDbContext<CourseGroup>.datas;
        }

        public void Update(CourseGroup data)
        {
            CourseGroup dbGroup = Get(g => g.Id == data.Id);


            dbGroup.Name = data.Name;

            dbGroup.Room = data.Room;
        }
    }
}

