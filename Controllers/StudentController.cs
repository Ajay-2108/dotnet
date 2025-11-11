using DemoProject.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DemoProject.Controllers
{
    public class StudentController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        [HttpGet("/get")]
        public JsonResult getDetails()
        {
            return Json(new { id = 1, name = "Ajay", age = 25, place = "Cbe" });
        }

        [HttpGet("/name/luc")]
        public JsonResult getObject()
        {
            return Json(new { count = 114665, name = "luc", gender = "male", probability = 0.99 });
        }

        [HttpGet("/getlist")]
        public JsonResult getStudents()
        {
            List<Student> students = new List<Student>();
            Address addr  =new Address{ state="Tn",country="India",zipcode=641205};
            

            students.Add(new Student { id = 1, name = "Ajay", place = "cbe", role = "Developer", address=addr });
            students.Add(new Student {id=2, name= "Krishna", place= "Chennai", role= "Admin" });
            students.Add(new Student {id=3, name= "Mayavan", place= "ooty", role= "HR" });
        

            return Json(students);


        }

        [HttpGet("/getemp")]
        public JsonResult getEmployees()
        {
            try
            {
                List<T1> empList = new List<T1>();
                string conString = "Data source=DESKTOP-L49QQ6D\\MSSQLSERVER01; Initial catalog=Ajaydb; Integrated security=true; Trust server certificate=true ";
                SqlConnection con = new SqlConnection(conString);
                con.Open();
                string query = "select * from T1";
                SqlCommand cmd = new SqlCommand(query,con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    empList.Add(
                        new T1
                        {
                            id = (int)reader["id"],
                            name = (string)reader["name"],
                            age = (int)reader["age"],
                            place = (string)reader["place"],
                            salary = (int)reader["salary"],
                        }
                    );
                }
                con.Close();
                return Json(empList);

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet("/getall")]
        
        public JsonResult getallUsers()
        {
            try
            {
                List<T1> empList = new List<T1>();
                string conString = "Data source=DESKTOP-L49QQ6D\\MSSQLSERVER01; Initial catalog=Ajaydb; Integrated security=true; Trust server certificate=true ";
                SqlConnection con = new SqlConnection(conString);
                con.Open();
                //string query = "select * from T1";
                SqlCommand cmd = new SqlCommand("getallsp",con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    empList.Add(
                        new T1
                        {
                            id = (int)reader["id"],
                            name = (string)reader["name"],
                            age = (int)reader["age"],
                            place = (string)reader["place"],
                            salary = (int)reader["salary"],
                        }
                    );
                }
                con.Close();
                return Json(new { success = true, data= empList });

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpPost("/adduser")]

        public JsonResult insertUser([FromBody] T1 t1obj)
        {
            try
            {
      
                string conString = "Data source=DESKTOP-L49QQ6D\\MSSQLSERVER01; Initial catalog=Ajaydb; Integrated security=true; Trust server certificate=true ";
                SqlConnection con = new SqlConnection(conString);
                con.Open();
                //string query = "select * from T1";

                SqlCommand cmd = new SqlCommand("postsp", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id",t1obj.id);
                cmd.Parameters.AddWithValue("@name",t1obj.name);
                cmd.Parameters.AddWithValue("@age",t1obj.age);
                cmd.Parameters.AddWithValue("@place",t1obj.place);
                cmd.Parameters.AddWithValue("@salary",t1obj.salary);
                 
              
                int countOfusers = cmd.ExecuteNonQuery();
                if (countOfusers > 0)
                {
                     
                    return Json(new {success=true, message="User added successfully" });
                }
                else
                {
                  
                    return Json(new { success = false, message = "Failed to add user" });
                }

            }
            catch (Exception e)
            {
                
                throw e;
            }
        }

        [HttpPut("/updateall")]

        public JsonResult updateuser([FromBody] T1 obj)
        {
            try
            {
                string text = "Data source=DESKTOP-L49QQ6D\\MSSQLSERVER01; Initial catalog=Ajaydb; Integrated security=true; Trust server certificate=true";
                SqlConnection a = new SqlConnection(text);
                a.Open();

                SqlCommand d = new SqlCommand("updatesp", a);
                d.CommandType = System.Data.CommandType.StoredProcedure;
                d.Parameters.AddWithValue("@id", obj.id);
                d.Parameters.AddWithValue("@name", obj.name);
                d.Parameters.AddWithValue("@age", obj.age);
                d.Parameters.AddWithValue("@place", obj.place);
                d.Parameters.AddWithValue("@salary", obj.salary);

                int value = d.ExecuteNonQuery();
                if (value > 0)
                {
                    return Json(new { success = true, message = "Successfuly added" });
                }
                else
                {
                    return Json(new { success = true, message = "Failed" });
                }
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        [HttpDelete("/deleteuser")]

        public JsonResult deleteuser([FromBody]T1 qwe)
        {
            try
            {
                string text = "Data source=DESKTOP-L49QQ6D\\MSSQLSERVER01; Initial catalog=Ajaydb; Integrated security=true; Trust server certificate=true";
                SqlConnection a = new SqlConnection(text);
                a.Open();

                SqlCommand asd = new SqlCommand("deletesp", a);
                asd.CommandType = System.Data.CommandType.StoredProcedure;
                asd.Parameters.AddWithValue("@id", qwe.id);
                int value = asd.ExecuteNonQuery();
                if (value > 0)
                {
                    return Json(new { success = true, message = "Deleted Successfuly" });
                }
                else
                {
                    return Json(new { success = true, message = "Failed to delete" });
                }
            }
            catch(Exception e)
            {
                throw e;
            }
        }
    } 
}
