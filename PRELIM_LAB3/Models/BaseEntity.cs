namespace PRELIM_LAB3.Models
{
    public abstract class BaseEntity : IDescribeable
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }

        public int GetAge()
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDay.Year;
            if (BirthDay > today.AddYears(-age)) age--;
            return age;
        }

        public string GetFullName()
        {
            return $"{FirstName} {MiddleName[0]}. {LastName}";
        }

        public virtual string GetDescription()
        {
            return $"{GetFullName()} {GetAge()}";
        }
    }
}
