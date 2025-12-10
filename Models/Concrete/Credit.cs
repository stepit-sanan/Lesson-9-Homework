using Lesson_9___Homework.Models.Abstract;

namespace Lesson_9___Homework.Models.Concrete;

internal class Credit : BaseEntity
{
    public Client Client { get; set; } = new();
    public double Amount { get; set; } = 0;
    public double Percent { get; set; } = 0; //ayliq faiz miqdari
    public int Duration { get; set; } = 0; //kredit aylari
    public double Payment { get; set; } = 0; //ayliq odenilecek mebleg
}
