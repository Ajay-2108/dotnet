

namespace DemoProject.Model
{
    public class Student
    {
        public int id { get; set; }
        public string name { get; set; }
        public string place { get; set; }
        public string role { get; set; }
        public Address address { get; set; }
    }

    public class Address
    {
        public string state { get; set; }
        public string country { get; set; }

        public int zipcode { get; set; }
        public string street { get; internal set; }
        public string name { get; internal set; }
        public string city { get; internal set; }
    }
    public class T1
    {
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public int salary { get; set; }
        public string place { get; set; }

    }
}
