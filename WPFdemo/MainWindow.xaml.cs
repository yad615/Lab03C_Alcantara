using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace WpfApp_Tecsup2023
{
    public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    public partial class MainWindow : Window
    {
        private string connectionString = @"Data Source=LAB411-020\SQLEXPRESS;Initial Catalog=Tecsup2023DB;Integrated Security=True;TrustServerCertificate=true";

        private List<Student> allStudents;

        public MainWindow()
        {
            InitializeComponent();
            LoadAllStudents();
        }

        private void LoadAllStudents()
        {
            try
            {
                allStudents = GetStudentsUsingDataReader();
                dgvStudents.ItemsSource = allStudents;

                MessageBox.Show($"✅ Datos cargados correctamente.\nTotal: {allStudents.Count} registros",
                               "Conexión Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"❌ Error SQL: {sqlEx.Message}\n\nVerifica:\n1. SQL Server ejecutándose\n2. Base de datos Tecsup2023DB existe\n3. Tabla Students con datos",
                               "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public List<Student> GetStudentsUsingDataReader()
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    using (SqlCommand sqlCommand = new SqlCommand("SELECT ProductId, Name, Price FROM Students ORDER BY ProductId", sqlConnection))
                    {
                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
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
            catch (Exception ex)
            {
                MessageBox.Show($"Error con DataReader: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return new List<Student>();
            }
        }

        private List<Student> SearchStudentsByName(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm) || allStudents == null)
            {
                return allStudents ?? new List<Student>();
            }

            return allStudents.Where(s => s.Name.ToLower().Contains(searchTerm.ToLower())).ToList();
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchTerm = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    MessageBox.Show("Por favor ingresa un término de búsqueda.", "Advertencia",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var filteredStudents = SearchStudentsByName(searchTerm);
                dgvStudents.ItemsSource = filteredStudents;

                if (filteredStudents.Count == 0)
                {
                    MessageBox.Show($"No se encontraron resultados para '{searchTerm}'.", "Sin resultados",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"🔍 Encontrados: {filteredStudents.Count} resultado(s) para '{searchTerm}'",
                                   "Búsqueda Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la búsqueda: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnMostrarTodos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (allStudents == null || allStudents.Count == 0)
                {
                    LoadAllStudents();
                    return;
                }

                dgvStudents.ItemsSource = allStudents;
                txtBuscar.Clear();

                MessageBox.Show($"📋 Mostrando todos los registros ({allStudents.Count} total)",
                               "Todos los Registros", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar registros: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}