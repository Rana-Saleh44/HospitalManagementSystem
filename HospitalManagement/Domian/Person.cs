namespace HospitalManagement.Domain
{
    abstract class Person
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }

        protected Person(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
    }
}
