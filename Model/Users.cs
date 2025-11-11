namespace DemoProject.Model
{
    public class Users
    {

        public int id { get; set; }
        public string name { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public Myaddress myaddress { get; set; }
        public int phone { get; set; }
        public string website { get; set; }
        public Company company { get; set; }
    }

    public class Company
    {
        public string name { get; set; }
        public string catchPhrase { get; set; }
        public string bs { get; set; }

    }

    public class Myaddress
    {
        public string street { get; set; }
        public string suite { get; set; }
        public string city { get; set; }
        public string zipcode { get; set; }
    }
}
