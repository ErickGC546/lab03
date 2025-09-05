using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab03
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public override string ToString()
        {
            return $"ID: {StudentId}, Nombre: {FirstName}, Apellido: {LastName}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString =
                "Data Source=LAB1502-002\\SQLEXPRESS;" +
                "Initial Catalog=Tecsup2023DB;" +
                "User Id=usererick;Pwd=123456;" +
                "TrustServerCertificate=true;";

            try
            {
                Console.WriteLine("=== Conexión a BD ===\n");

                Console.WriteLine("=== Lista de estudiantes (DataTable) ===");
                DataTable dt = GetStudentsWithDataTable(connectionString);
                foreach (DataRow row in dt.Rows)
                {
                    Console.WriteLine($"{row["StudentId"]}: {row["FirstName"]} {row["LastName"]}");
                }

                Console.WriteLine();

                Console.WriteLine("=== Lista de estudiantes (List<Student>) ===");
                List<Student> students = GetStudentsWithReader(connectionString);
                foreach (var s in students)
                {
                    Console.WriteLine($"{s.StudentId}: {s.FirstName} {s.LastName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }

        static DataTable GetStudentsWithDataTable(string connStr)
        {
            using (var conn = new SqlConnection(connStr))
            using (var da = new SqlDataAdapter("SELECT StudentId, FirstName, LastName FROM Students ORDER BY StudentId", conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt); // desconectado
                return dt;
            }
        }

        static List<Student> GetStudentsWithReader(string connStr)
        {
            var list = new List<Student>();
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("SELECT StudentId, FirstName, LastName FROM Students ORDER BY StudentId", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }
    }
}