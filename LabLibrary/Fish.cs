using System;

namespace LabLibrary
{
    public class Fish : Animal
    {
        public bool IsOceanic { get; private set; }

        public Fish() : base()
        {
            IsOceanic = false;
        }

        public Fish(int age, double weight, bool isOceanic) : base(age, weight)
        {
            IsOceanic = isOceanic;
        }

        public Fish(int age, double weight, string gender, bool isOceanic)
            : base(age, weight, gender)
        {
            IsOceanic = isOceanic;
        }

        public Fish(Fish other) : base(other)
        {
            IsOceanic = other.IsOceanic;
        }

        public void SetWaterType(bool isOceanic) => IsOceanic = isOceanic;
        public void ToggleWaterType() => IsOceanic = !IsOceanic;

        public override void ShowInfo()
        {
            string water = IsOceanic ? "океанічна" : "прісноводна";
            Console.WriteLine($"[Риба] Вік: {Age}, Вага: {Weight} кг, Стать: {Gender}, Вода: {water}");
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Fish other) return false;
            return base.Equals(other) && IsOceanic == other.IsOceanic;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), IsOceanic);
    }
}