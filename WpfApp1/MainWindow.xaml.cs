using Microsoft.Data.SqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{

    public partial class MainWindow : Window
    {
        private readonly string connectionString =
             "Data Source=LAB1502-002\\SQLEXPRESS;" +
             "Initial Catalog=Tecsup2023DB;" +
             "User Id=usererick;Pwd=123456;" +
             "TrustServerCertificate=true;";

        public MainWindow()
        {
            InitializeComponent();
            LoadAllStudents(); 
        }

        private void LoadAllStudents()
        {
            var students = new List<Student>();

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("SELECT StudentId, FirstName, LastName FROM Students ORDER BY StudentId", conn))
            {
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        students.Add(new Student
                        {
                            StudentId = Convert.ToInt32(rdr["StudentId"]),
                            FirstName = rdr["FirstName"].ToString(),
                            LastName = rdr["LastName"].ToString()
                        });
                    }
                }
            }

            dgStudents.ItemsSource = students;
        }

        private List<Student> SearchStudents(string term)
        {
            var list = new List<Student>();

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                @"SELECT StudentId, FirstName, LastName
                  FROM Students
                  WHERE FirstName LIKE @q OR LastName LIKE @q
                  ORDER BY StudentId", conn))
            {
                cmd.Parameters.AddWithValue("@q", $"%{term}%");
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Student
                        {
                            StudentId = Convert.ToInt32(rdr["StudentId"]),
                            FirstName = rdr["FirstName"].ToString(),
                            LastName = rdr["LastName"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string term = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(term))
            {
                LoadAllStudents();
            }
            else
            {
                dgStudents.ItemsSource = SearchStudents(term);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            LoadAllStudents();
        }
    }

    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}