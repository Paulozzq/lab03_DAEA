using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace lab03
{
    internal class Program
    {
        private static readonly string connectionString =
            "Data Source=LAB1502-04;" +
            "Initial Catalog=Tecsup2023DB;" +
            "User Id=userTecsup; Pwd=12345678;" +
            "TrustServerCertificate=true";

        static void Main(string[] args)
        {
            DataTable dt = GetStudentsDataTable();
            Console.WriteLine("Listado desde DataTable:");
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["StudentId"]} - {row["FirstName"]} {row["LastName"]}");
            }

            var students = GetStudentsList();
            Console.WriteLine("\nListado desde List<Student>:");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.StudentId} - {s.FirstName} {s.LastName}");
            }
        }

        static DataTable GetStudentsDataTable()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT StudentId, FirstName, LastName FROM Students", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        static List<Student> GetStudentsList()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("SELECT StudentId, FirstName, LastName FROM Students", connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        StudentId = Convert.ToInt32(reader["StudentId"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString()
                    });
                }
            }
            return students;
        }
    }
}
