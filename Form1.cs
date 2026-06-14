using System;
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace GazProm
{
    public partial class AuthForm : Form
    {
        // ������ ����������� � SQLite
        private const string ConnectionString = "Data Source=GazProm.db;Version=3;";

        public AuthForm()
        {
            InitializeComponent();
            InitializeDatabase();
            StyleForm();
        }

        private void StyleForm()
        {
            // Настройка стиля формы
            this.BackColor = System.Drawing.Color.MidnightBlue; // Менее темный фон
            this.ForeColor = System.Drawing.Color.White;
            this.Text = "Авторизация в GazProm";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Настройка текстовых компонентов
            lblLogin.ForeColor = System.Drawing.Color.White;
            lblPassword.ForeColor = System.Drawing.Color.White;

            // Стилизация полей ввода
            txtLogin.BackColor = System.Drawing.Color.DarkSlateGray;
            txtLogin.ForeColor = System.Drawing.Color.White;
            txtLogin.BorderStyle = BorderStyle.FixedSingle;

            txtPassword.BackColor = System.Drawing.Color.DarkSlateGray;
            txtPassword.ForeColor = System.Drawing.Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            // Стилизация кнопки
            btnLogin.BackColor = System.Drawing.Color.SteelBlue;
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderColor = System.Drawing.Color.LightBlue;
            btnLogin.FlatAppearance.BorderSize = 2;
        }

        private void InitializeDatabase()
        {
            //   ,   
            if (!System.IO.File.Exists("GazProm.db"))
            {
                SQLiteConnection.CreateFile("GazProm.db");

                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    var command = new SQLiteCommand(
                        "CREATE TABLE IF NOT EXISTS users (" +
                        "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                        "FIO TEXT NOT NULL, " +
                        "login TEXT NOT NULL UNIQUE, " +
                        "password TEXT NOT NULL)", connection);

                    command.ExecuteNonQuery();

                    // ���������� ��������� ������������ (��� ������������)
                    var insertCommand = new SQLiteCommand(
                        "INSERT INTO users (FIO, login, password) VALUES " +
                        "('Иванов Иван Иванович', 'admin', @password)", connection);

                    string hashedPassword = HashPassword("admin123");
                    insertCommand.Parameters.AddWithValue("@password", hashedPassword);
                    insertCommand.ExecuteNonQuery();
                }
            }
        }

        private string HashPassword(string password)
        {
            // SHA-256
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    var command = new SQLiteCommand(
                        "SELECT FIO FROM users WHERE login = @login AND password = @password",
                        connection);

                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", HashPassword(password));

                    var result = command.ExecuteScalar();

                    if (result != null)
                    {
                        string userFio = result.ToString();
                        MessageBox.Show($"Добро пожаловать, {userFio}!", "Успешная авторизация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Открываем главную форму и закрываем форму авторизации
                        MainForm mainForm = new MainForm(userFio);
                        this.Hide();
                        mainForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ���, ��������������� ���������� �����
        private void InitializeComponent()
        {
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(30, 30);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(66, 25);
            lblLogin.TabIndex = 0;
            lblLogin.Text = "Логин:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(30, 50);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(200, 31);
            txtLogin.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(30, 80);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(78, 25);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Пароль:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(30, 100);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 31);
            txtPassword.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(30, 161);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(200, 41);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Войти";
            btnLogin.Click += btnLogin_Click;
            // 
            // AuthForm
            // 
            ClientSize = new Size(260, 221);
            Controls.Add(lblLogin);
            Controls.Add(txtLogin);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Name = "AuthForm";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
    }
}