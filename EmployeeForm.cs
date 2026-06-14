using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace GazProm
{
    public partial class EmployeeForm : Form
    {
        private const string ConnectionString = "Data Source=GazProm.db;Version=3;";
        private int employeeId = -1; // -1 означает, что создаем нового сотрудника
        
        public EmployeeForm()
        {
            InitializeComponent();
            StyleForm();
            Text = "Добавление сотрудника";
        }
        
        public EmployeeForm(int id)
        {
            InitializeComponent();
            StyleForm();
            employeeId = id;
            Text = "Редактирование сотрудника";
            LoadEmployeeData();
        }
        
        private void StyleForm()
        {
            // Стиль формы
            this.BackColor = Color.MidnightBlue;
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(500, 500);
            
            // Стиль полей ввода
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox txtBox)
                {
                    txtBox.BackColor = Color.FromArgb(45, 45, 85);
                    txtBox.ForeColor = Color.White;
                    txtBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarForeColor = Color.White;
                    dtp.CalendarMonthBackground = Color.FromArgb(45, 45, 85);
                }
                else if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.SteelBlue;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.LightBlue;
                    btn.FlatAppearance.BorderSize = 1;
                }
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.White;
                }
            }
        }
        
        private void LoadEmployeeData()
        {
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM stuff WHERE id = @id";
                    
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", employeeId);
                        
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFio.Text = reader.GetString(1);
                                dtpBirthDate.Value = DateTime.Parse(reader.GetString(2));
                                txtPhone.Text = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                txtEmail.Text = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                txtAddress.Text = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                txtPosition.Text = reader.GetString(6);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных сотрудника: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка обязательных полей
                if (string.IsNullOrWhiteSpace(txtFio.Text) || string.IsNullOrWhiteSpace(txtPosition.Text))
                {
                    MessageBox.Show("Необходимо заполнить ФИО и должность", "Предупреждение", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    
                    if (employeeId == -1)
                    {
                        // Добавление нового сотрудника
                        string query = @"
                            INSERT INTO stuff (fio, birth_date, phone, mail, adress, post) 
                            VALUES (@fio, @birth_date, @phone, @mail, @adress, @post)";
                        
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@fio", txtFio.Text.Trim());
                            command.Parameters.AddWithValue("@birth_date", dtpBirthDate.Value.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                            command.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());
                            command.Parameters.AddWithValue("@adress", txtAddress.Text.Trim());
                            command.Parameters.AddWithValue("@post", txtPosition.Text.Trim());
                            
                            command.ExecuteNonQuery();
                        }
                        
                        MessageBox.Show("Сотрудник успешно добавлен", "Информация", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Обновление существующего сотрудника
                        string query = @"
                            UPDATE stuff 
                            SET fio = @fio, birth_date = @birth_date, phone = @phone, 
                                mail = @mail, adress = @adress, post = @post
                            WHERE id = @id";
                        
                        using (var command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@fio", txtFio.Text.Trim());
                            command.Parameters.AddWithValue("@birth_date", dtpBirthDate.Value.ToString("yyyy-MM-dd"));
                            command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                            command.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());
                            command.Parameters.AddWithValue("@adress", txtAddress.Text.Trim());
                            command.Parameters.AddWithValue("@post", txtPosition.Text.Trim());
                            command.Parameters.AddWithValue("@id", employeeId);
                            
                            command.ExecuteNonQuery();
                        }
                        
                        MessageBox.Show("Данные сотрудника успешно обновлены", "Информация", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        
        private void InitializeComponent()
        {
            this.lblFio = new Label();
            this.txtFio = new TextBox();
            this.lblBirthDate = new Label();
            this.dtpBirthDate = new DateTimePicker();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblPosition = new Label();
            this.txtPosition = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            
            // Настройка формы
            this.SuspendLayout();
            
            // Стили лейблов
            int labelX = 30;
            int fieldX = 160;
            int startY = 30;
            int fieldWidth = 280;
            int rowHeight = 40;
            
            // ФИО
            this.lblFio.Text = "ФИО:";
            this.lblFio.AutoSize = true;
            this.lblFio.Location = new Point(labelX, startY);
            
            this.txtFio.Width = fieldWidth;
            this.txtFio.Location = new Point(fieldX, startY);
            
            // Дата рождения
            startY += rowHeight;
            this.lblBirthDate.Text = "Дата рождения:";
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new Point(labelX, startY);
            
            this.dtpBirthDate.Width = fieldWidth;
            this.dtpBirthDate.Location = new Point(fieldX, startY);
            this.dtpBirthDate.Format = DateTimePickerFormat.Short;
            
            // Телефон
            startY += rowHeight;
            this.lblPhone.Text = "Телефон:";
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new Point(labelX, startY);
            
            this.txtPhone.Width = fieldWidth;
            this.txtPhone.Location = new Point(fieldX, startY);
            
            // Email
            startY += rowHeight;
            this.lblEmail.Text = "Email:";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(labelX, startY);
            
            this.txtEmail.Width = fieldWidth;
            this.txtEmail.Location = new Point(fieldX, startY);
            
            // Адрес
            startY += rowHeight;
            this.lblAddress.Text = "Адрес:";
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new Point(labelX, startY);
            
            this.txtAddress.Width = fieldWidth;
            this.txtAddress.Location = new Point(fieldX, startY);
            
            // Должность
            startY += rowHeight;
            this.lblPosition.Text = "Должность:";
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new Point(labelX, startY);
            
            this.txtPosition.Width = fieldWidth;
            this.txtPosition.Location = new Point(fieldX, startY);
            
            // Кнопки
            startY += rowHeight * 2;
            int buttonWidth = 120;
            int buttonHeight = 40;
            
            this.btnSave.Text = "Сохранить";
            this.btnSave.Size = new Size(buttonWidth, buttonHeight);
            this.btnSave.Location = new Point(fieldX, startY);
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Size = new Size(buttonWidth, buttonHeight);
            this.btnCancel.Location = new Point(fieldX + buttonWidth + 20, startY);
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            // Добавляем элементы на форму
            this.Controls.Add(this.lblFio);
            this.Controls.Add(this.txtFio);
            this.Controls.Add(this.lblBirthDate);
            this.Controls.Add(this.dtpBirthDate);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        
        private Label lblFio;
        private TextBox txtFio;
        private Label lblBirthDate;
        private DateTimePicker dtpBirthDate;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPosition;
        private TextBox txtPosition;
        private Button btnSave;
        private Button btnCancel;
    }
} 