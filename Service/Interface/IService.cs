namespace Lesson_9___Homework.Service.Abstract;

internal interface IService<T>
{
    void Add(T obj);
    void DeleteByID(Guid id);
    void Update(T obj);
    List<T> GetAll();
}
