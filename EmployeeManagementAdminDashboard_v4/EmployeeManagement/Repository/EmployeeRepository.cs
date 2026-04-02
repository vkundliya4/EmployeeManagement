using EmployeeManagement.Data;
using EmployeeManagement.Interface;
using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace EmployeeManagement.Repository
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }
        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("EmpConnection"));
        }

        public LoginRequest? GetLoginDetails(string username, string password)
        {
            using var con = GetConnection();
            using var cmd = new SqlCommand(
                "SELECT LoginId, UserName, Password FROM tblLogin WHERE UserName = @username AND Password = @password",
                con);

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            con.Open();

            using var dr = cmd.ExecuteReader();

            if (dr.Read())   // only one record needed
            {
                return new LoginRequest
                {
                    LoginId = Convert.ToInt32(dr["LoginId"]),
                    Username = dr["UserName"].ToString()!,
                    Password = dr["Password"].ToString()!
                };
            }

            return null;   // if no user found        


        }
        public (IEnumerable<Employee>, int) GetAllEmployees(int pageNumber, int pageSize, string? search)
        {
            var employees = new List<Employee>();
            int totalRecords = 0;

            using var con = GetConnection();
            con.Open();

            // Total Count
            var countCmd = new SqlCommand(
                "SELECT COUNT(*) FROM tblEmployee WHERE (@Search IS NULL OR Name LIKE '%' + @Search + '%' OR Email LIKE '%' + @Search + '%')",
                con);

            countCmd.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
            totalRecords = (int)countCmd.ExecuteScalar();

            // Data Query
            int offset = (pageNumber - 1) * pageSize;

            var cmd = new SqlCommand(@"
        SELECT * FROM tblEmployee
        WHERE (@Search IS NULL OR Name LIKE '%' + @Search + '%'
        OR Email LIKE '%' + @Search + '%')
        ORDER BY Id
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY", con);

            cmd.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Offset", offset);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                employees.Add(new Employee
                {
                    Id = (int)dr["Id"],
                    Name = dr["Name"].ToString()!,
                    Email = dr["Email"].ToString()!
                });
            }

            return (employees, totalRecords);
        }



        //public IEnumerable<Employee> GetAll(int pageNumber, int pageSize, string? search)
        //{
        //    var list = new List<Employee>();
        //    using var con = GetConnection();
        //    //using var cmd = new SqlCommand("Select * from tblEmployee", con);
        //    using var cmd = new SqlCommand("SELECT * FROM tblEmployee WHERE(@Search IS NULL OR Name LIKE '%' + @Search + '%' OR Email LIKE '%' + @Search + '%') ORDER BY Id OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY", con);
        //    cmd.Parameters.AddWithValue("@Offset", (pageNumber-1) * pageSize);
        //    cmd.Parameters.AddWithValue("@PageSize", pageSize);
        //    cmd.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
        //    con.Open();

        //    using var dr = cmd.ExecuteReader();

        //    while (dr.Read())
        //    {

        //        list.Add(new Employee
        //        {
        //            Id = (int)dr["Id"],
        //            Name = dr["Name"].ToString()!,
        //            Age = (int)dr["Age"],
        //            Email = dr["Email"].ToString()!,
        //        });

        //    }
        //    con.Close();

        //    return list;
        //}
        public Employee GetEmpById(int id) 
        {
            using var con = GetConnection();
            using var cmd = new SqlCommand("Select * from tblEmployee where Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while(dr.Read())
            {
                return new Employee
                {
                    Id = (int)dr["Id"],
                    Name = dr["Name"].ToString()!,
                    Age = (int)dr["Age"],
                    Email = dr["Email"].ToString()!,

                };
            }
            con.Close();
            return null;
        
        }

        public void AddEmployee(Employee employee)
        {
            using var con = GetConnection();
            using var cmd = new SqlCommand("insert into tblEmployee(Name,Age,Email)values(@Name,@Age,@Email)", con);
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Age", employee.Age);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return;
        }

        public void UpdateEmployee(Employee employee) 
        {
            using var con = GetConnection();
            using var cmd = new SqlCommand("update tblEmployee set Name=@Name, Age=@Age, Email=@Email where Id=@Id", con);
            cmd.Parameters.AddWithValue("@Id", employee.Id);
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Age", employee.Age);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return;
        }
    }
}
