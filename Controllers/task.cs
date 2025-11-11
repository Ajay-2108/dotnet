using DemoProject.Model;

namespace DemoProject.Controllers
{
    internal class task
    {
        public int id { get; set; }
        public string name { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public Address address { get; set; }
        public object company { get; internal set; }
        public int phone { get; internal set; }
        public string website { get; internal set; }
    }
}