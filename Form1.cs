using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiFaceRec
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=LEGION5\\SQLSERVER;Database=AttendanceSystem;Trusted_Connection=True;";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        public void LoadClassData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT MaLop, Ten FROM Class"; // Thay "Class" bằng tên bảng thực tế của bạn
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    // Xóa dữ liệu cũ trong DataGridView trước khi thêm mới
                    dataGridView1.Rows.Clear();

                    // Đọc dữ liệu từ cơ sở dữ liệu và thêm vào DataGridView
                    while (reader.Read())
                    {
                        // Đảm bảo lấy đúng kiểu giá trị
                        string maLop = reader["MaLop"].ToString();
                        string ten = reader["Ten"].ToString();

                        // Thêm hàng vào DataGridView với các giá trị chuỗi
                        dataGridView1.Rows.Add(maLop, ten);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }
    }
}
