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

namespace WorkDB_Leshukov
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=DENISLESHUKOV;Initial Catalog=DDO;Integrated Security=True";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"
    SELECT 
    Шифр_работы,
    Название,
    Трудоемкость
FROM Работы
WHERE Трудоемкость > 100
ORDER BY Трудоемкость DESC";

            ExecuteQuery(query);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                ShowTable(comboBox1.SelectedItem.ToString());
            }
            if (comboBox1.SelectedIndex == 0)
            {
                panel2.Visible = false;
                panel1.Visible = true;
                panel3.Visible = false;
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                panel3.Visible = true;
                panel1.Visible = false;
                panel2.Visible = false;
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                panel3.Visible = false;
                panel2.Visible = true;
                panel1.Visible = false;
            }
            else
            {
                panel3.Visible = false;
                panel1.Visible = false;
                panel2.Visible = false;
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = @"
    SELECT 
    Шифр_работы,
    Название,
    Трудоемкость,
    Дата_завершения
FROM Работы
ORDER BY Дата_завершения";
            ExecuteQuery(query);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string query = @"
    SELECT 
        п.Номер AS [Номер поручения],
        п.Дата_выдачи,
        CONVERT(NVARCHAR(50), п.Работа) AS [Работа],
        п.Плановая_дата,
        п.Реальная_дата,
        п.Трудоемкость AS [Трудоемкость поручения],
        с.Табельный_номер,
        с.ФИО,
        с.Должность,
        -- Расчет просрочки
        CASE 
            WHEN п.Реальная_дата IS NULL AND п.Плановая_дата < GETDATE() 
            THEN DATEDIFF(day, п.Плановая_дата, GETDATE())
            ELSE 0 
        END AS [Дней просрочки]
    FROM Поручения п
    INNER JOIN Сотрудники с ON п.Сотрудник = с.Табельный_номер
    ORDER BY п.Плановая_дата";

            ExecuteQuery(query);
        }
        private void ExecuteQuery(string query)
        {

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connect);
                DataTable dataTable = new DataTable();

                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }


        }


        private void ShowTable(string tableName)
        {

            string query = $"SELECT * FROM [{tableName}]";

            using (SqlConnection connect = new SqlConnection(connectionString))
            {
                connect.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connect);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string idEmployee = textBox6.Text;
            string idWork = textBox7.Text;
            string idPoruch = textBox8.Text;

            if (string.IsNullOrWhiteSpace(idEmployee) || !int.TryParse(idEmployee, out int id) || id <= 0 && panel3.Visible)
            {
                AddEmployee();
            }
            else
            {
                UpdateEmployee(id);
            }

            if (string.IsNullOrWhiteSpace(idWork) || !int.TryParse(idWork, out int idW) || idW <= 0 && panel2.Visible)
            {
                AddWork();

            }
            else
            {
                UpdateWork(idW);

            }

            if (string.IsNullOrWhiteSpace(idPoruch) || !int.TryParse(idPoruch, out int idP) || idP <= 0 && panel1.Visible)
            {
                AddPoruch();
            }
            else
            {
                UpdatePoruch(idP);
            }


        }
        private void AddEmployee()
        {
            string fio = textBox3.Text;
            string position = textBox5.Text;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Сотрудники (ФИО, Должность) VALUES (@fio, @position)",
                    conn);
                cmd.Parameters.AddWithValue("@fio", fio);
                cmd.Parameters.AddWithValue("@position", position);
                cmd.ExecuteNonQuery();

            }
        }
        private void UpdateEmployee(int id)
        {
            using (SqlConnection checkConn = new SqlConnection(connectionString))
            {
                checkConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Сотрудники WHERE Табельный_номер = @id", checkConn);
                checkCmd.Parameters.AddWithValue("@id", id);
                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show($"Поручение с номером {id} не найдено");
                    return;
                }
            }
            string fio = textBox3.Text;
            string position = textBox5.Text;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Сотрудники SET ФИО = @fio, Должность = @position WHERE Табельный_номер = @id",
                    conn);
                cmd.Parameters.AddWithValue("@fio", fio);
                cmd.Parameters.AddWithValue("@position", position);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();


            }
        }

        private void AddWork()
        {
            string name = textBox1.Text;
            int complexity = (int)numericUpDown1.Value;
            DateTime date = dateTimePicker4.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Работы (Название, Трудоемкость, Дата_завершения) VALUES (@name, @complexity, @date)",
                    conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@complexity", complexity);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.ExecuteNonQuery();

            }
        }

        private void UpdateWork(int id)
        {
            using (SqlConnection checkConn = new SqlConnection(connectionString))
            {
                checkConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Работы WHERE Шифр_Работы = @id", checkConn);
                checkCmd.Parameters.AddWithValue("@id", id);
                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show($"Поручение с номером {id} не найдено");
                    return;
                }
            }
            string name = textBox1.Text;
            int complexity = (int)numericUpDown1.Value;
            DateTime date = dateTimePicker4.Value;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Работы SET Название = @name, Трудоемкость = @complexity, Дата_завершения = @date WHERE Шифр_работы = @id",
                    conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@complexity", complexity);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Работа обновлена");
            }
        }
        private void AddPoruch()
        {
            DateTime dateIssue = dateTimePicker3.Value;
            string work = textBox2.Text;
            string employee = textBox4.Text;
            int complexity = (int)numericUpDown2.Value;
            DateTime planDate = dateTimePicker1.Value;
            DateTime realDate = dateTimePicker2.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Поручения 
            (Дата_выдачи, Работа, Сотрудник, Трудоемкость, Плановая_дата, Реальная_дата) 
            VALUES (@dateIssue, @work, @employee, @complexity, @planDate, @realDate)",
                    conn);

                cmd.Parameters.AddWithValue("@dateIssue", dateIssue);
                cmd.Parameters.AddWithValue("@work", work);
                cmd.Parameters.AddWithValue("@employee", employee);
                cmd.Parameters.AddWithValue("@complexity", complexity);
                cmd.Parameters.AddWithValue("@planDate", planDate);



                cmd.ExecuteNonQuery();
                MessageBox.Show("Поручение добавлено");
            }
        }

        private void UpdatePoruch(int id)
        {
            using (SqlConnection checkConn = new SqlConnection(connectionString))
            {
                checkConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Поручения WHERE Номер = @id", checkConn);
                checkCmd.Parameters.AddWithValue("@id", id);
                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show($"Поручение с номером {id} не найдено");
                    return;
                }
            }
            DateTime dateIssue = dateTimePicker3.Value;
            string work = textBox2.Text;
            string employee = textBox4.Text;
            int complexity = (int)numericUpDown2.Value;
            DateTime planDate = dateTimePicker1.Value;
            DateTime realDate = dateTimePicker2.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Поручения SET 
            Дата_выдачи = @dateIssue,
            Работа = @work,
            Сотрудник = @employee,
            Трудоемкость = @complexity,
            Плановая_дата = @planDate,
            Реальная_дата = @realDate
            WHERE Номер = @id",
                    conn);

                cmd.Parameters.AddWithValue("@dateIssue", dateIssue);
                cmd.Parameters.AddWithValue("@work", work);
                cmd.Parameters.AddWithValue("@employee", employee);
                cmd.Parameters.AddWithValue("@complexity", complexity);
                cmd.Parameters.AddWithValue("@planDate", planDate);



                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли строка
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления");
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // Получаем ID из первой ячейки выбранной строки
            if (selectedRow.Cells[0].Value == null)
            {
                MessageBox.Show("Не удалось получить ID записи");
                return;
            }

            int id = Convert.ToInt32(selectedRow.Cells[0].Value);
            string idColumnName = dataGridView1.Columns[0].Name; // Имя столбца с ID

            // Определяем таблицу по текущему контексту или содержимому DataGridView
            string tableName = DetermineTableName();

            // Запрос подтверждения
            DialogResult result = MessageBox.Show($"Удалить запись с ID {id}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            // SQL-запрос в зависимости от таблицы
            string query = "";
            string idParamName = "";

            switch (tableName)
            {
                case "Сотрудники":
                    query = "DELETE FROM Сотрудники WHERE Табельный_номер = @id";
                    idParamName = "Табельный номер";
                    break;
                case "Работы":
                    query = "DELETE FROM Работы WHERE Шифр_работы = @id";
                    idParamName = "Шифр работы";
                    break;
                case "Поручения":
                    query = "DELETE FROM Поручения WHERE Номер = @id";
                    idParamName = "Номер";
                    break;
                default:
                    MessageBox.Show("Неизвестная таблица");
                    return;
            }


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Запись успешно удалена");
                }
                else
                {
                    MessageBox.Show("Запись не найдена");
                }
            }
        }
        private string DetermineTableName()
        {
            string name_table = "";
            if(comboBox1.SelectedItem != null)
            {
                name_table = comboBox1.SelectedItem.ToString();
            }
            return name_table;
        }
    }
}

    


