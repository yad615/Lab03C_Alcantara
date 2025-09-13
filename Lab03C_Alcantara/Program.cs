using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Lab03C_Alcantara
{
    public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"ID: {ProductId}, Nombre: {Name}, Precio: {Price:F2}";
        }
    }

    internal class Program
    {
        private static string connectionString = @"Data Source=LAB411-020\SQLEXPRESS;Initial Catalog=Tecsup2023DB;Integrated Security=True";

        static void Main(string[] args)
        {
            Console.WriteLine("=== LAB03C - ALCANTARA - TECSUP ===\n");

            try
            {
                Console.WriteLine("4. Función que retorna una lista de estudiantes usando DataTable (Conectada):");
                Console.WriteLine(new string('=', 70));
                var studentsDataTable = GetStudentsUsingDataTable();
                DisplayDataTable(studentsDataTable);

                Console.WriteLine("\n" + new string('-', 70) + "\n");

                Console.WriteLine("5. Función que retorna una lista de estudiantes usando Lista de Objetos (Desconectada):");
                Console.WriteLine(new string('=', 70));
                var studentsList = GetStudentsUsingObjectList();
                DisplayStudentsList(studentsList);

                Console.WriteLine("\n" + new string('-', 70));
                Console.WriteLine($"Total de registros procesados: {studentsList.Count}");
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"Error de SQL Server: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general: {ex.Message}");
            }

            Console.WriteLine("\n=== FIN DEL PROGRAMA ===");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        public static DataTable GetStudentsUsingDataTable()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT ProductId, Name, Price FROM Students ORDER BY ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static List<Student> GetStudentsUsingObjectList()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT ProductId, Name, Price FROM Students ORDER BY ProductId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Name = reader["Name"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"])
                            };
                            students.Add(student);
                        }
                    }
                }
            }
            return students;
        }

        private static void DisplayDataTable(DataTable dt)
        {
            Console.WriteLine($"\n{"ID",-5} {"NOMBRE",-25} {"PRECIO",-12}");
            Console.WriteLine(new string('─', 45));
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["ProductId"],-5} {row["Name"],-25} {Convert.ToDecimal(row["Price"]),-10:F2}");
            }
        }

        private static void DisplayStudentsList(List<Student> students)
        {
            Console.WriteLine($"\n{"ID",-5} {"NOMBRE",-25} {"PRECIO",-12}");
            Console.WriteLine(new string('─', 45));
            foreach (Student student in students)
            {
                Console.WriteLine($"{student.ProductId,-5} {student.Name,-25} {student.Price,-10:F2}");
            }
        }
    }
}
