using CurdProj.Model;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace CurdProj.AdoNet;

public class AdoDbContext
{
    public AdoDbContext()
    {
        Batteries.Init();
    }
    public IEnumerable<Employee> GetAllEmployee()
    {
        DataTable table = new DataTable();
        List<Employee> employees = new List<Employee>();
        using (SqliteConnection con = new SqliteConnection($"Data Source = {Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmployeeDb.db") }"))
        {
            SqliteCommand cmd = new SqliteCommand("Select * from employee", con);
            con.Open();
            SqliteDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                {
                    Employee employee = new Employee();
                    employee.Id = int.Parse(reader["Id"].ToString() ?? "0");
                    employee.Name = reader["Name"].ToString() ?? string.Empty;
                    employee.Address = reader["Address"].ToString() ?? string.Empty;
                    employee.City = reader["City"].ToString() ?? string.Empty;
                    employee.Salary = double.Parse(reader["Salary"].ToString() ?? "0.00");
                    employees.Add(employee);
                }
            }
        }
        return employees;
    }

    public int AddEmployee(Employee employee)
    {
        using (var con = new SqliteConnection($"Data Source = {Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmployeeDb.db")}"))
        {
            SqliteCommand cmd = new SqliteCommand($"Insert into employee(Name,Address,City,Salary) values('{employee.Name}','{employee.Address}', '{employee.City}','{employee.Salary}' ); ",con);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }
    public int EditEmployee(Employee employee)
    {
        using (var con = new SqliteConnection($"Data Source = {Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmployeeDb.db")}"))
        {
            SqliteCommand cmd = new SqliteCommand($"Update employee set Name = '{employee.Name}', Address = '{employee.Address}', City = '{employee.City}', Salary = '{employee.Salary}' where Id = {employee.Id};", con);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }
    public int DelEmployee(Employee employee)
    {
        using (var con = new SqliteConnection($"Data Source = {Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmployeeDb.db")}"))
        {
            SqliteCommand cmd = new SqliteCommand($"Delete From employee where Id={employee.Id}; ", con);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
