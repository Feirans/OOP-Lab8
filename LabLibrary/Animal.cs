using System;

namespace LabLibrary
{
    public class Animal : IComparable<Animal>
    {
        public int Age { get; protected set; }
        public double Weight { get; protected set; }
        public string Gender { get; protected set; }

       
        public Animal()
        {
            Age = 0;
            Weight = 1.0;
            Gender = "Невідома";
        }

        public Animal(int age, double weight)
        {
            Age = age >= 0 ? age : 0;
            Weight = weight > 0 ? weight : 0.1;
            Gender = "Невідома";
        }

        public Animal(int age, double weight, string gender)
        {
            Age = age >= 0 ? age : 0;
            Weight = weight > 0 ? weight : 0.1;
            Gender = string.IsNullOrWhiteSpace(gender) ? "Невідома" : gender;
        }

        public Animal(Animal other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Age = other.Age;
            Weight = other.Weight;
            Gender = other.Gender;
        }

        public void ChangeAge(int newAge)
        {
            if (newAge >= 0) Age = newAge;
        }

        public void ChangeWeight(double newWeight)
        {
            if (newWeight > 0) Weight = newWeight;
        }

        public void ChangeGender(string newGender)
        {
            if (!string.IsNullOrWhiteSpace(newGender)) Gender = newGender;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"[Тварина] Вік: {Age}, Вага: {Weight} кг, Стать: {Gender}");
        }

        public int CompareTo(Animal? other)
        {
            if (other == null) return 1;
            int ageCmp = Age.CompareTo(other.Age);
            return ageCmp != 0 ? ageCmp : Weight.CompareTo(other.Weight);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Animal other) return false;
            return Age == other.Age &&
                   Math.Abs(Weight - other.Weight) < 0.0001 &&
                   Gender == other.Gender;
        }

        public override int GetHashCode() => HashCode.Combine(Age, Weight, Gender);
    }
}