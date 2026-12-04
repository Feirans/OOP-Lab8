using System;

namespace LabLibrary
{
    public class Bird : Animal
    {
        public bool CanFly { get; private set; }

        public Bird() : base()
        {
            CanFly = true;
        }

        public Bird(int age, double weight, bool canFly) : base(age, weight)
        {
            CanFly = canFly;
        }

        public Bird(int age, double weight, string gender, bool canFly)
            : base(age, weight, gender)
        {
            CanFly = canFly;
        }

        public Bird(Bird other) : base(other)
        {
            CanFly = other.CanFly;
        }

        public void SetCanFly(bool canFly) => CanFly = canFly;
        public void ToggleCanFly() => CanFly = !CanFly;

        public override void ShowInfo()
        {
            string fly = CanFly ? "літає" : "не літає";
            Console.WriteLine($"[Птах] Вік: {Age}, Вага: {Weight} кг, Стать: {Gender}, Польоти: {fly}");
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Bird other) return false;
            return base.Equals(other) && CanFly == other.CanFly;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), CanFly);
    }
}