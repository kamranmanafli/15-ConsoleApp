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
            throw new NotImplementedException();
        }

        public CourseGroup Get(Predicate<CourseGroup> predicate)
        {
            return predicate != null ? AppDbContext<CourseGroup>.datas.Find(predicate) : null;
        }

        public List<CourseGroup> GetAll(Predicate<CourseGroup> predicate)
        {
            throw new NotImplementedException();
        }

        public void Update(CourseGroup data)
        {
            throw new NotImplementedException();
        }
    }
}

