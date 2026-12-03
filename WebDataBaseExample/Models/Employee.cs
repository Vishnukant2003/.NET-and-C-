using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;

namespace WebDataBaseExample.Models
{
    public class Employee
    {
        [Key]
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Basic { get; set; }
            public int DeptId { get; set; }
        public static Employee GetSingleEmp(int Id)
        {
            SqlConnection sc = new SqlConnection();
            Employee emp = new Employee();
            //Data Source=(localdb)\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30
            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.StoredProcedure;
                //Use @placeholders instead of string concatenation/interpolation
                cmdInsert.CommandText = "GetSingleEmp";

                cmdInsert.Parameters.AddWithValue("@Id", Id);
                SqlDataReader dr = cmdInsert.ExecuteReader();
                //Console.WriteLine("success");
                if (dr.Read())
                {
                    emp = new Employee 
                    {
                       Id = Convert.ToInt32(dr["Id"]),
                       Name = Convert.ToString(dr["Name"])!,
                       Basic = Convert.ToDecimal(dr["Basic"]),
                       DeptId = Convert.ToInt32(dr["DeptId"])

                    };
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally { sc.Close(); }

            return emp;
        }
        public static void Create(Employee obj)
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

                //lstEmp.Add(o);

                //Console.WriteLine("success");
            }
            catch (Exception e)
            {
                throw;
                //Console.WriteLine(e.Message);
            }
            finally 
            {
                sc.Close();
            }


        }

        public static List<Employee> GetAllEmp()
        {
            List<Employee> lstEmp = new List<Employee>();

            SqlConnection sc = new SqlConnection();

            sc.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";
            
            try
            {
                sc.Open();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = sc;
                cmdInsert.CommandType = CommandType.StoredProcedure;
                //Use @placeholders instead of string concatenation/interpolation
                cmdInsert.CommandText = "GetAllEmployees";


                SqlDataReader data = cmdInsert.ExecuteReader();
                while (data.Read())
                {
                    Employee o = new Employee();

                    o.Id = data.GetInt32("Id");
                    o.Name = data.GetString("Name");
                    o.DeptId = data.GetInt32("DeptId");
                    o.Basic = data.GetDecimal("Basic");

                    lstEmp.Add(o);

                }

                //Console.WriteLine("success");
            }
            catch (Exception e)
            {
                throw;
                //Console.WriteLine(e.Message);
            }
            finally 
            {
                sc.Close(); 
            }
            return lstEmp;
        }

        //public static void Update(Employee obj)
        //{
        //    SqlConnection cn = new SqlConnection();
        //    //Data Source=(localdb)\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30
        //    cn.ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=HydNov26;Integrated Security=True";
        //    try
        //    {
        //        cn.Open();

        //        SqlCommand cmdInsert = new SqlCommand();
        //        cmdInsert.Connection = cn;
        //        cmdInsert.CommandType = CommandType.Text;
        //        //cmdInsert.CommandText = "insert into Employees values (4,'Abhay', 5000, 10)";
        //        cmdInsert.CommandText = "update Employees set Name=@Name,Basic=@Basic,DeptId=@DeptId where Id=@Id;";

        //        cmdInsert.Parameters.AddWithValue("@Id", obj.Id);
        //        cmdInsert.Parameters.AddWithValue("@Name", obj.Name);
        //        cmdInsert.Parameters.AddWithValue("@Basic", obj.Basic);
        //        cmdInsert.Parameters.AddWithValue("@DeptId", obj.DeptId);

        //        cmdInsert.ExecuteNonQuery();


        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //    finally
        //    {
        //        cn.Close();
        //    }

        //}

        public static void Update(Employee obj)
        {
            SqlConnection cn = new SqlConnection();

            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand();

                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;

                cmd.CommandText = "UPDATE Employees SET Name=@Name, Basic=@Basic, DeptId=@DeptId WHERE Id=@Id";

                cmd.Parameters.AddWithValue("@Id", obj.Id);
                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@Basic", obj.Basic);
                cmd.Parameters.AddWithValue("@DeptId", obj.DeptId);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    Console.WriteLine("Employee Updated Successfully");
                }
                else
                {
                    Console.WriteLine("Employee Not Found");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cn.Close();
            }
        }
    }
    
    }
