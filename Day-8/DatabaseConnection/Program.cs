using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;
namespace DatabaseConnection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Connect();
            //Insert1();

            //Insert2(employee);
            //Employee employee = new Employee { Id = 10, Name = "Parshu", Basic = 9000, DeptId = 10 };
            //Insert3(employee);
            //Employee employee = new Employee { Id = 30, Name = "Parshu1", Basic = 90000, DeptId = 10 };
            //Insert4(employee);
            //deletion of employee

            //Employee emp = new Employee{Id = 30};
            //Delete(emp);
            GetSingleval();

            Employee emp = new Employee
            {
                Id = 30,             // MUST match an existing Id in your Employees table
                Name = "Rahul",      // New name (up to 50 characters)
                Basic = 45000.50m,   // New salary (use 'm' suffix for decimal; max 999999.99)
                DeptId = 2
            };
            Update(emp);
        }
        static void Connect()
        {
            SqlConnection sc = new SqlConnection();
            sc.ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                Console.WriteLine("success");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                sc.Close();
            }
        } //building a connection using SqlConnection class

        static void Insert1()
        {
            SqlConnection sc = new SqlConnection ();
        
            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.Text;
                //cmdInsert.CommandText = "insert into Departments values(10,"IT")"
                cmdInsert.CommandText = "insert into Employees values(1,'Vishnu',5000,10)";
                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch(Exception e) 
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }
        
        
        } //insert using simple executeNonQuery (its a method usedd to insert a only one query) 

        static void Insert2(Employee obj)
        {
            SqlConnection sc = new SqlConnection();
            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.Text;

                // Added the missing semicolon (;) at the end of this line
                cmdInsert.CommandText = $"insert into Employees values({obj.Id},'{obj.Name}',{obj.Basic},{obj.DeptId});";

                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                sc.Close();
            }
        }//insert using Employee class and using string interpolation  ($"") 

        static void Insert3(Employee obj)
        {
            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.Text;
                //Use @placeholders instead of string concatenation/interpolation
                cmdInsert.CommandText = "insert into Employees values(@Id,@Name,@Basic,@DeptId)";
                
                // Bind the C# object values to the SQL placeholders
                cmdInsert.Parameters.AddWithValue("@Id", obj.Id);
                cmdInsert.Parameters.AddWithValue("@Name", obj.Name);
                cmdInsert.Parameters.AddWithValue("@Basic", obj.Basic);
                cmdInsert.Parameters.AddWithValue("@DeptId", obj.DeptId);
                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }


        }

        static void Insert4(Employee obj)
        {
            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.StoredProcedure;
                //Use @placeholders instead of string concatenation/interpolation
                cmdInsert.CommandText = "InsertEmployee";

                // Bind the C# object values to the SQL placeholders
                cmdInsert.Parameters.AddWithValue("@Id", obj.Id);
                cmdInsert.Parameters.AddWithValue("@Name", obj.Name);
                cmdInsert.Parameters.AddWithValue("@Basic", obj.Basic);
                cmdInsert.Parameters.AddWithValue("@DeptId", obj.DeptId);
                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }


        }

        static void Delete(Employee obj)
        {
            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdDelete = new SqlCommand();
                cmdDelete.Connection = sc;
                cmdDelete.CommandType = CommandType.StoredProcedure;
                //Use @placeholders instead of string concatenation/interpolation
                cmdDelete.CommandText = "DeleteEmp";

                cmdDelete.Parameters.AddWithValue("@Id", obj.Id);


                cmdDelete.ExecuteNonQuery();

                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }


        }

        static void Update(Employee obj)
        {
            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdUpdate = new SqlCommand();
                cmdUpdate.Connection = sc;
                cmdUpdate.CommandType = CommandType.StoredProcedure;
                //Use @placeholders instead of string concatenation/interpolation
                cmdUpdate.CommandText = "UpdateEmployee";

          
                cmdUpdate.Parameters.AddWithValue("@Id", obj.Id);
                cmdUpdate.Parameters.AddWithValue("@Name", obj.Name);
                cmdUpdate.Parameters.AddWithValue("@Basic", obj.Basic);
                cmdUpdate.Parameters.AddWithValue("@DeptId", obj.DeptId);

                cmdUpdate.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }


        }

        static void GetSingleval(Employee obj)
        {
            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.Text;
                //Use @placeholders instead of string concatenation/interpolation
                cmdInsert.CommandText = "select count(*) from employees";

                // Bind the C# object values to the SQL placeholders
                //cmdInsert.Parameters.AddWithValue("@Id", obj.Id);
                //cmdInsert.Parameters.AddWithValue("@Name", obj.Name);
                //cmdInsert.Parameters.AddWithValue("@Basic", obj.Basic);
                //cmdInsert.Parameters.AddWithValue("@DeptId", obj.DeptId);
                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }


        }

        static void GetAllEmployee(Employee obj){
            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.Text;
                //Use @placeholders instead of string concatenation/interpolation
                cmdInsert.CommandText = "select count(*) from employees";

                
                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("success");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }


        }
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Basic { get; set; }
        public int DeptId { get; set; }
    }
}
