namespace Lesson_9___Homework.Service.Interface;

internal interface IBankService
{
    void UpdatePercent(double percent);
    double GetPercent();
    void SaveAllChanges();
}
