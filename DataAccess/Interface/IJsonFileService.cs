namespace Lesson_9___Homework.DataAccess.Interface;

internal interface IJsonFileService<T>
{
    List<T> LoadData();
    void SaveDatas(List<T> datas);
}
