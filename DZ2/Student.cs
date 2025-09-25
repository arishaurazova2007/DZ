using System;

namespace DZ2
{
    internal class Student
    {
        public string LastName { get; internal set; }
        public string FirstName { get; internal set; }
        public int ID { get; internal set; }
        public DateTime BirthDate { get; internal set; }
        public char Category { get; internal set; }
        public Drink DrinkInfo { get; internal set; }
        public double Volume { get; internal set; }
    }
}