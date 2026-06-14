using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GazProm
{
    public partial class MainForm : Form
    {
        private const string ConnectionString = "Data Source=GazProm.db;Version=3;";
        private Panel activePanel = null;
        private Button activeButton = null;
        private string currentUserFio = "";

        // Основные панели для контента
        private Panel panelHome;
        private Panel panelEmployees;
        private Panel panelPasses;
        private Panel panelClients;
        private Panel panelSupplies;

        // Элементы бокового меню
        private Panel panelMenu;
        private Button btnHome;
        private Button btnEmployees;
        private Button btnPasses;
        private Button btnClients;
        private Button btnSupplies;
        private Label lblLogo;

        // В начале класса, после объявления существующих переменных добавим новые переменные
        private Label lblYesterdayTitle;
        private Label lblYesterdayPasses;
        private Label lblYesterdayVacation;
        private Label lblYesterdaySick;
        private Label lblTodayTitle;

        private FlowLayoutPanel flowLayoutClients;
        private FlowLayoutPanel flowLayoutSupplies;

        // В начало класса (или секцию полей)
        private Label lblBlockYesterdayTitle;
        private Label lblBlockTodayTitle;

        private Panel panelPassesContent;

        public MainForm(string userFio)
        {
            InitializeComponent();
            StyleForm();
            currentUserFio = userFio;
            
            // Создаем необходимые таблицы в БД при первом запуске
            InitializeTables();
            
            // При запуске открываем главную вкладку
            OpenChildForm(panelHome, btnHome);
            UpdateHomeStats();
        }

        private void StyleForm()
        {
            // Стиль основной формы
            this.BackColor = Color.MidnightBlue;
            this.ForeColor = Color.White;
            this.Text = "Система учета GazProm";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 700);

            // Стиль кнопок меню
            foreach (Control ctrl in panelMenu.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.FromArgb(30, 30, 70);
                    btn.ForeColor = Color.Gainsboro;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                    btn.Width = 120;
                    btn.Height = 40;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                }
            }

            // Стиль панелей контента
            var contentPanels = new[] { panelHome, panelEmployees, panelPasses, panelClients, panelSupplies };
            foreach (var panel in contentPanels)
            {
                if (panel != null)
                {
                    panel.BackColor = Color.MidnightBlue;
                }
            }
        }

        private void InitializeTables()
        {
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    // Создаем таблицу сотрудников, если она не существует
                    string createStuffTable = @"
                    CREATE TABLE IF NOT EXISTS stuff (
                        id INTEGER PRIMARY KEY AUTOINCREMENT, 
                        fio TEXT NOT NULL, 
                        birth_date TEXT NOT NULL,
                        phone TEXT,
                        mail TEXT,
                        adress TEXT,
                        post TEXT NOT NULL
                    )";

                    // Создаем таблицу пропусков, если она не существует
                    string createMissTable = @"
                    CREATE TABLE IF NOT EXISTS miss (
                        id INTEGER PRIMARY KEY AUTOINCREMENT, 
                        worker_id INTEGER NOT NULL,
                        date TEXT NOT NULL,
                        reason TEXT NOT NULL,
                        FOREIGN KEY (worker_id) REFERENCES stuff(id)
                    )";

                    // Создаем таблицу клиентов
                    string createClientsTable = @"
                    CREATE TABLE IF NOT EXISTS clients (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        organisation TEXT NOT NULL,
                        client_type TEXT NOT NULL,
                        adress TEXT,
                        number TEXT,
                        volume REAL,
                        debt REAL
                    )";

                    // Создаем таблицу поставок
                    string createSuppliesTable = @"
                    CREATE TABLE IF NOT EXISTS supplies (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        delivery_date TEXT NOT NULL,
                        supplier TEXT NOT NULL,
                        volume REAL,
                        cost REAL,
                        shipment_place TEXT,
                        receipt_place TEXT,
                        status TEXT
                    )";

                    using (var command = new SQLiteCommand(createStuffTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SQLiteCommand(createMissTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SQLiteCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SQLiteCommand(createSuppliesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Проверим наличие сотрудников, если нет - добавим тестовых
                    using (var command = new SQLiteCommand("SELECT COUNT(*) FROM stuff", connection))
                    {
                        var count = Convert.ToInt32(command.ExecuteScalar());
                        if (count == 0)
                        {
                            // Добавляем тестовых сотрудников
                            string[] testEmployees = new string[]
                            {
                                "('Петров Петр Петрович', '1980-05-15', '+7 (999) 123-45-67', 'petrov@mail.ru', 'г. Москва, ул. Ленина 10', 'Инженер')",
                                "('Сидорова Елена Александровна', '1985-10-22', '+7 (999) 234-56-78', 'sidorova@mail.ru', 'г. Москва, ул. Гагарина 15', 'Бухгалтер')",
                                "('Кузнецов Андрей Иванович', '1975-03-08', '+7 (999) 345-67-89', 'kuznetsov@mail.ru', 'г. Москва, пр. Мира 25', 'Начальник отдела')"
                            };

                            foreach (var emp in testEmployees)
                            {
                                using (var insertCommand = new SQLiteCommand(
                                    $"INSERT INTO stuff (fio, birth_date, phone, mail, adress, post) VALUES {emp}", connection))
                                {
                                    insertCommand.ExecuteNonQuery();
                                }
                            }

                            // Добавляем тестовые пропуски
                            string today = DateTime.Now.ToString("yyyy-MM-dd");
                            string[] testMisses = new string[]
                            {
                                $"(1, '{today}', 'отпуск')",
                                $"(2, '{today}', 'больничный')"
                            };

                            foreach (var miss in testMisses)
                            {
                                using (var insertCommand = new SQLiteCommand(
                                    $"INSERT INTO miss (worker_id, date, reason) VALUES {miss}", connection))
                                {
                                    insertCommand.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации базы данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenChildForm(Panel panel, Button button)
        {
            if (activePanel != null)
            {
                activePanel.Visible = false;
            }

            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(30, 30, 70);
                activeButton.ForeColor = Color.Gainsboro;
            }

            activePanel = panel;
            activeButton = button;

            button.BackColor = Color.FromArgb(50, 50, 90);
            button.ForeColor = Color.White;
            panel.Visible = true;
            panel.BringToFront();

            // Загружаем данные при открытии соответствующей панели
            if (panel == panelEmployees)
            {
                LoadEmployees();
            }
            else if (panel == panelPasses)
            {
                LoadPasses();
            }
            else if (panel == panelClients)
            {
                LoadClients();
            }
            else if (panel == panelSupplies)
            {
                LoadSupplies();
            }
            else if (panel == panelHome)
            {
                UpdateHomeStats();
            }
        }

        private void UpdateHomeStats()
        {
            try
            {
                if (lblTotalEmployees == null || lblTotalPasses == null || lblVacation == null || lblSick == null ||
                    lblYesterdayPasses == null || lblYesterdayVacation == null || lblYesterdaySick == null ||
                    lblBlockTodayTitle == null || lblBlockYesterdayTitle == null)
                {
                    return;
                }

                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string yesterday = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                int totalEmployees = 0;
                int totalPasses = 0;
                int totalVacation = 0;
                int totalSick = 0;
                int yesterdayPasses = 0;
                int yesterdayVacation = 0;
                int yesterdaySick = 0;

                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    using (var command = new SQLiteCommand("SELECT COUNT(*) FROM stuff", connection))
                    {
                        totalEmployees = Convert.ToInt32(command.ExecuteScalar());
                    }
                    using (var command = new SQLiteCommand($"SELECT COUNT(*) FROM miss WHERE date = '{today}'", connection))
                    {
                        totalPasses = Convert.ToInt32(command.ExecuteScalar());
                    }
                    using (var command = new SQLiteCommand($"SELECT COUNT(*) FROM miss WHERE date = '{today}' AND reason = 'отпуск'", connection))
                    {
                        totalVacation = Convert.ToInt32(command.ExecuteScalar());
                    }
                    using (var command = new SQLiteCommand($"SELECT COUNT(*) FROM miss WHERE date = '{today}' AND reason = 'больничный'", connection))
                    {
                        totalSick = Convert.ToInt32(command.ExecuteScalar());
                    }
                    using (var command = new SQLiteCommand($"SELECT COUNT(*) FROM miss WHERE date = '{yesterday}'", connection))
                    {
                        yesterdayPasses = Convert.ToInt32(command.ExecuteScalar());
                    }
                    using (var command = new SQLiteCommand($"SELECT COUNT(*) FROM miss WHERE date = '{yesterday}' AND reason = 'отпуск'", connection))
                    {
                        yesterdayVacation = Convert.ToInt32(command.ExecuteScalar());
                    }
                    using (var command = new SQLiteCommand($"SELECT COUNT(*) FROM miss WHERE date = '{yesterday}' AND reason = 'больничный'", connection))
                    {
                        yesterdaySick = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                // Обновляем заголовки блоков
                lblBlockTodayTitle.Text = $"Статистика на {DateTime.Now:dd.MM.yyyy}";
                lblBlockYesterdayTitle.Text = $"Статистика за {DateTime.Now.AddDays(-1):dd.MM.yyyy}";

                // Обновляем значения
                lblTotalEmployees.Text = $"Всего сотрудников: {totalEmployees}";
                lblTotalPasses.Text = $"Отсутствуют сегодня: {totalPasses}";
                lblVacation.Text = $"В отпуске: {totalVacation}";
                lblSick.Text = $"На больничном: {totalSick}";
                lblYesterdayPasses.Text = $"Отсутствовали: {yesterdayPasses}";
                lblYesterdayVacation.Text = $"В отпуске: {yesterdayVacation}";
                lblYesterdaySick.Text = $"На больничном: {yesterdaySick}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статистики: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployees(string searchText = "")
        {
            try
            {
                flowLayoutEmployees.Controls.Clear();
                
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    
                    string query = "SELECT * FROM stuff";
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        query += $" WHERE fio LIKE '%{searchText}%' OR post LIKE '%{searchText}%'";
                    }
                    
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string fio = reader.GetString(1);
                                string birthDate = reader.GetString(2);
                                string phone = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                string mail = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                string address = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                string post = reader.GetString(6);
                                
                                // Создаем карточку сотрудника
                                Panel card = new Panel
                                {
                                    Width = flowLayoutEmployees.Width - 30,
                                    Height = 100,
                                    BackColor = Color.FromArgb(40, 40, 80),
                                    Margin = new Padding(5, 5, 5, 10),
                                    Padding = new Padding(10),
                                    Tag = id
                                };
                                
                                // ФИО и должность
                                Label lblCardFio = new Label
                                {
                                    Text = fio,
                                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                                    ForeColor = Color.White,
                                    AutoSize = true,
                                    Location = new Point(15, 15)
                                };
                                
                                Label lblCardPost = new Label
                                {
                                    Text = post,
                                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                                    ForeColor = Color.LightGray,
                                    AutoSize = true,
                                    Location = new Point(15, 40)
                                };
                                
                                // Контактная информация
                                Label lblCardContact = new Label
                                {
                                    Text = $"Тел: {phone} | Email: {mail}",
                                    Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                                    ForeColor = Color.LightGray,
                                    AutoSize = true,
                                    Location = new Point(15, 65)
                                };
                                
                                // Кнопки управления
                                Button btnEdit = new Button
                                {
                                    Text = "✎",
                                    Width = 40,
                                    Height = 30,
                                    FlatStyle = FlatStyle.Flat,
                                    BackColor = Color.SteelBlue,
                                    ForeColor = Color.White,
                                    Location = new Point(card.Width - 100, 35),
                                    Tag = id
                                };
                                btnEdit.FlatAppearance.BorderSize = 0;
                                
                                Button btnDelete = new Button
                                {
                                    Text = "✕",
                                    Width = 40,
                                    Height = 30,
                                    FlatStyle = FlatStyle.Flat,
                                    BackColor = Color.Crimson,
                                    ForeColor = Color.White,
                                    Location = new Point(card.Width - 50, 35),
                                    Tag = id
                                };
                                btnDelete.FlatAppearance.BorderSize = 0;
                                
                                btnEdit.Click += (s, e) => EditEmployee((int)((Button)s).Tag);
                                btnDelete.Click += (s, e) => DeleteEmployee((int)((Button)s).Tag);
                                
                                card.Controls.Add(lblCardFio);
                                card.Controls.Add(lblCardPost);
                                card.Controls.Add(lblCardContact);
                                card.Controls.Add(btnEdit);
                                card.Controls.Add(btnDelete);
                                
                                flowLayoutEmployees.Controls.Add(card);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сотрудников: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditEmployee(int id)
        {
            var employeeForm = new EmployeeForm(id);
            if (employeeForm.ShowDialog() == DialogResult.OK)
            {
                // Обновляем список сотрудников и статистику
                LoadEmployees();
                UpdateHomeStats();
            }
        }

        private void DeleteEmployee(int id)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить этого сотрудника?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SQLiteConnection(ConnectionString))
                    {
                        connection.Open();
                        
                        // Сначала удаляем все связанные записи о пропусках
                        using (var command = new SQLiteCommand(
                            "DELETE FROM miss WHERE worker_id = @id", connection))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                        
                        // Затем удаляем самого сотрудника
                        using (var command = new SQLiteCommand(
                            "DELETE FROM stuff WHERE id = @id", connection))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                    }
                    
                    MessageBox.Show("Сотрудник успешно удален", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Обновляем список сотрудников
                    LoadEmployees();
                    // Обновляем статистику на главной
                    UpdateHomeStats();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении сотрудника: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadPasses()
        {
            try
            {
                panelPassesContent.Controls.Clear();
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT id, fio FROM stuff ORDER BY fio";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            int index = 0;
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string fio = reader.GetString(1);
                                var margin = index == 0 ? new Padding(10, 60, 10, 10) : new Padding(10, 10, 10, 10);
                                Panel rowPanel = new Panel
                                {
                                    Width = panelPassesContent.Width - 40,
                                    Height = 60,
                                    BackColor = Color.FromArgb(40, 40, 80),
                                    Margin = margin,
                                    Tag = id
                                };
                                Label lblFio = new Label
                                {
                                    Text = fio,
                                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                                    ForeColor = Color.White,
                                    BackColor = Color.FromArgb(40, 40, 80),
                                    AutoSize = true,
                                    Location = new Point(15, 15)
                                };
                                CheckBox chkPass = new CheckBox
                                {
                                    Text = "Пропуск",
                                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                                    ForeColor = Color.White,
                                    Location = new Point(rowPanel.Width - 250, 12),
                                    Tag = id
                                };
                                ComboBox cmbReason = new ComboBox
                                {
                                    DropDownStyle = ComboBoxStyle.DropDownList,
                                    Width = 120,
                                    Location = new Point(rowPanel.Width - 120, 12),
                                    Enabled = false,
                                    Tag = id
                                };
                                cmbReason.Items.Add("отпуск");
                                cmbReason.Items.Add("больничный");
                                cmbReason.SelectedIndex = 0;
                                // Проверяем, есть ли уже пропуск на сегодня
                                string today = DateTime.Now.ToString("yyyy-MM-dd");
                                using (var missCommand = new SQLiteCommand(
                                    "SELECT reason FROM miss WHERE worker_id = @id AND date = @date", connection))
                                {
                                    missCommand.Parameters.AddWithValue("@id", id);
                                    missCommand.Parameters.AddWithValue("@date", today);
                                    var result = missCommand.ExecuteScalar();
                                    if (result != null)
                                    {
                                        chkPass.Checked = true;
                                        cmbReason.Enabled = true;
                                        cmbReason.SelectedItem = result.ToString();
                                    }
                                }
                                chkPass.CheckedChanged += (s, e) =>
                                {
                                    CheckBox checkbox = (CheckBox)s;
                                    int workerId = (int)checkbox.Tag;
                                    ComboBox comboBox = null;
                                    foreach (Control c in checkbox.Parent.Controls)
                                    {
                                        if (c is ComboBox cb && (int)cb.Tag == workerId)
                                        {
                                            comboBox = cb;
                                            break;
                                        }
                                    }
                                    if (comboBox != null)
                                    {
                                        comboBox.Enabled = checkbox.Checked;
                                    }
                                };
                                rowPanel.Controls.Add(lblFio);
                                rowPanel.Controls.Add(chkPass);
                                rowPanel.Controls.Add(cmbReason);
                                panelPassesContent.Controls.Add(rowPanel);
                                index++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка пропусков: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void InitializeComponent()
        {
            // Инициализация компонентов формы
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Создание панели меню (сверху)
            panelMenu = new Panel
            {
                BackColor = Color.FromArgb(30, 30, 70),
                Dock = DockStyle.Top,
                Height = 60
            };

            // Создание логотипа
            lblLogo = new Label
            {
                Text = "GazProm",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            panelMenu.Controls.Add(lblLogo);

            // Создание кнопок меню
            btnHome = CreateMenuButton("Главная", 0);
            btnEmployees = CreateMenuButton("Сотрудники", 1);
            btnPasses = CreateMenuButton("Пропуски", 2);
            btnClients = CreateMenuButton("Потребители", 3);
            btnSupplies = CreateMenuButton("Поставки", 4);

            // Добавление кнопок в меню
            int buttonStartX = 200;
            int buttonSpacing = 10;
            Button[] buttons = { btnHome, btnEmployees, btnPasses, btnClients, btnSupplies };
            foreach (var button in buttons)
            {
                button.Location = new Point(buttonStartX, 10);
                panelMenu.Controls.Add(button);
                buttonStartX += button.Width + buttonSpacing;
            }

            // Создание основных панелей
            panelHome = new Panel { Dock = DockStyle.Fill, Visible = false };
            panelEmployees = new Panel { Dock = DockStyle.Fill, Visible = false };
            panelPasses = new Panel { Dock = DockStyle.Fill, Visible = false };
            panelClients = new Panel { Dock = DockStyle.Fill, Visible = false };
            panelSupplies = new Panel { Dock = DockStyle.Fill, Visible = false };

            // Добавление панелей на форму
            this.Controls.AddRange(new Control[] {
                panelHome,
                panelEmployees,
                panelPasses,
                panelClients,
                panelSupplies,
                panelMenu
            });

            // Настройка обработчиков событий
            btnHome.Click += (s, e) => OpenChildForm(panelHome, btnHome);
            btnEmployees.Click += (s, e) => OpenChildForm(panelEmployees, btnEmployees);
            btnPasses.Click += (s, e) => OpenChildForm(panelPasses, btnPasses);
            btnClients.Click += (s, e) => OpenChildForm(panelClients, btnClients);
            btnSupplies.Click += (s, e) => OpenChildForm(panelSupplies, btnSupplies);

            // Инициализация панелей
            InitializeHomePanel();
            InitializeEmployeesPanel();
            InitializePassesPanel();
            InitializeClientsPanel();
            InitializeSuppliesPanel();
        }

        private Button CreateMenuButton(string text, int position)
        {
            return new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.FromArgb(30, 30, 70),
                ForeColor = Color.Gainsboro,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Width = 120,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private Panel CreateContentPanel()
        {
            return new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.MidnightBlue,
                Visible = false
            };
        }

        private void InitializeClientsPanel()
        {
            panelClients.Controls.Clear();
            // Верхняя панель для кнопки
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 10, 10, 10)
            };
            var btnAddClient = new Button
            {
                Text = "Добавить",
                Width = 120,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 40, 80),
                ForeColor = Color.White
            };
            btnAddClient.Click += (s, e) => AddClient();
            topPanel.Controls.Add(btnAddClient);

            // Контейнер для списка клиентов
            flowLayoutClients = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 30, 70),
                Padding = new Padding(10)
            };
            // Сначала список, потом верхняя панель!
            panelClients.Controls.Add(flowLayoutClients);
            panelClients.Controls.Add(topPanel);
        }

        private void InitializeSuppliesPanel()
        {
            panelSupplies.Controls.Clear();
            // Верхняя панель для кнопки
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 10, 10, 10)
            };
            var btnAddSupply = new Button
            {
                Text = "Добавить",
                Width = 120,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 40, 80),
                ForeColor = Color.White
            };
            btnAddSupply.Click += (s, e) => AddSupply();
            topPanel.Controls.Add(btnAddSupply);

            // Контейнер для списка поставок
            flowLayoutSupplies = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 30, 70),
                Padding = new Padding(10)
            };
            // Сначала список, потом верхняя панель!
            panelSupplies.Controls.Add(flowLayoutSupplies);
            panelSupplies.Controls.Add(topPanel);
        }

        private Label lblDate;
        private Label lblUser;
        private Label lblTotalEmployees;
        private Label lblTotalPasses;
        private Label lblVacation;
        private Label lblSick;
        
        private TextBox txtSearchEmployee;
        private Button btnSearch;
        private Button btnAddEmployee;
        private FlowLayoutPanel flowLayoutEmployees;
        
        private void SavePassesChanges()
        {
            try
            {
                List<(int workerId, bool isAbsent, string reason)> changes = new List<(int, bool, string)>();
                
                // Собираем все изменения из контролов
                foreach (Control control in panelPassesContent.Controls)
                {
                    if (control is Panel rowPanel)
                    {
                        int workerId = (int)rowPanel.Tag;
                        bool isChecked = false;
                        string reason = "";
                        
                        foreach (Control c in rowPanel.Controls)
                        {
                            if (c is CheckBox chk && (int)chk.Tag == workerId)
                            {
                                isChecked = chk.Checked;
                            }
                            else if (c is ComboBox cmb && (int)cmb.Tag == workerId)
                            {
                                reason = cmb.SelectedItem?.ToString() ?? "отпуск";
                            }
                        }
                        
                        changes.Add((workerId, isChecked, reason));
                    }
                }
                
                // Применяем изменения в базе данных
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string today = DateTime.Now.ToString("yyyy-MM-dd");
                    
                    // Сначала удаляем все пропуски на сегодня
                    using (var command = new SQLiteCommand("DELETE FROM miss WHERE date = @date", connection))
                    {
                        command.Parameters.AddWithValue("@date", today);
                        command.ExecuteNonQuery();
                    }
                    
                    // Затем добавляем новые пропуски согласно изменениям
                    foreach (var change in changes)
                    {
                        if (change.isAbsent)
                        {
                            using (var command = new SQLiteCommand(
                                "INSERT INTO miss (worker_id, date, reason) VALUES (@worker_id, @date, @reason)", 
                                connection))
                            {
                                command.Parameters.AddWithValue("@worker_id", change.workerId);
                                command.Parameters.AddWithValue("@date", today);
                                command.Parameters.AddWithValue("@reason", change.reason);
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
                
                MessageBox.Show("Изменения успешно сохранены", "Информация", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Обновляем статистику и перезагружаем список
                UpdateHomeStats();
                LoadPasses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении изменений: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClients()
        {
            flowLayoutClients.Controls.Clear();
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM clients ORDER BY organisation";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Panel card = new Panel
                        {
                            Width = flowLayoutClients.Width - 30,
                            Height = 100,
                            BackColor = Color.FromArgb(40, 40, 80),
                            Margin = new Padding(5, 5, 5, 10),
                            Padding = new Padding(10)
                        };

                        // Создаем метки для отображения информации
                        var lblOrganisation = new Label
                        {
                            Text = $"Организация: {reader["organisation"]}",
                            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                            ForeColor = Color.White,
                            AutoSize = true,
                            Location = new Point(10, 10)
                        };

                        var lblInfo = new Label
                        {
                            Text = $"Тип: {reader["client_type"]} | Адрес: {reader["adress"]} | Телефон: {reader["number"]}",
                            Font = new Font("Segoe UI", 10F),
                            ForeColor = Color.Gainsboro,
                            AutoSize = true,
                            Location = new Point(10, 35)
                        };

                        var lblVolume = new Label
                        {
                            Text = $"Объем: {reader["volume"]} | Задолженность: {reader["debt"]}",
                            Font = new Font("Segoe UI", 10F),
                            ForeColor = Color.Gainsboro,
                            AutoSize = true,
                            Location = new Point(10, 60)
                        };

                        // Добавляем кнопки редактирования и удаления
                        var btnEdit = new Button
                        {
                            Text = "Редактировать",
                            Width = 100,
                            Height = 30,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.FromArgb(60, 60, 100),
                            ForeColor = Color.White,
                            Location = new Point(card.Width - 230, 35)
                        };

                        var btnDelete = new Button
                        {
                            Text = "Удалить",
                            Width = 100,
                            Height = 30,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.FromArgb(180, 60, 60),
                            ForeColor = Color.White,
                            Location = new Point(card.Width - 120, 35)
                        };

                        int clientId = Convert.ToInt32(reader["id"]);
                        btnEdit.Click += (s, e) => EditClient(clientId);
                        btnDelete.Click += (s, e) => DeleteClient(clientId);

                        // Добавляем элементы на карточку
                        card.Controls.Add(lblOrganisation);
                        card.Controls.Add(lblInfo);
                        card.Controls.Add(lblVolume);
                        card.Controls.Add(btnEdit);
                        card.Controls.Add(btnDelete);

                        flowLayoutClients.Controls.Add(card);
                    }
                }
            }
        }

        private void EditClient(int id)
        {
            var form = new ClientForm(id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void DeleteClient(int id)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить этого клиента?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SQLiteConnection(ConnectionString))
                    {
                        connection.Open();
                        using (var command = new SQLiteCommand(
                            "DELETE FROM clients WHERE id = @id", connection))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                    }
                    
                    MessageBox.Show("Клиент успешно удален", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LoadClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении клиента: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadSupplies()
        {
            flowLayoutSupplies.Controls.Clear();
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM supplies ORDER BY delivery_date DESC";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Panel card = new Panel
                        {
                            Width = flowLayoutSupplies.Width - 30,
                            Height = 120,
                            BackColor = Color.FromArgb(40, 40, 80),
                            Margin = new Padding(5, 5, 5, 10),
                            Padding = new Padding(10)
                        };

                        // Создаем метки для отображения информации
                        var lblDate = new Label
                        {
                            Text = $"Дата поставки: {Convert.ToDateTime(reader["delivery_date"]).ToString("dd.MM.yyyy")}",
                            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                            ForeColor = Color.White,
                            AutoSize = true,
                            Location = new Point(10, 10)
                        };

                        var lblSupplier = new Label
                        {
                            Text = $"Поставщик: {reader["supplier"]}",
                            Font = new Font("Segoe UI", 10F),
                            ForeColor = Color.Gainsboro,
                            AutoSize = true,
                            Location = new Point(10, 35)
                        };

                        var lblDetails = new Label
                        {
                            Text = $"Объем: {reader["volume"]} | Стоимость: {reader["cost"]}",
                            Font = new Font("Segoe UI", 10F),
                            ForeColor = Color.Gainsboro,
                            AutoSize = true,
                            Location = new Point(10, 60)
                        };

                        var lblPlaces = new Label
                        {
                            Text = $"Отгрузка: {reader["shipment_place"]} | Получение: {reader["receipt_place"]} | Статус: {reader["status"]}",
                            Font = new Font("Segoe UI", 10F),
                            ForeColor = Color.Gainsboro,
                            AutoSize = true,
                            Location = new Point(10, 85)
                        };

                        // Добавляем кнопки редактирования и удаления
                        var btnEdit = new Button
                        {
                            Text = "Редактировать",
                            Width = 100,
                            Height = 30,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.FromArgb(60, 60, 100),
                            ForeColor = Color.White,
                            Location = new Point(card.Width - 230, 45)
                        };

                        var btnDelete = new Button
                        {
                            Text = "Удалить",
                            Width = 100,
                            Height = 30,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.FromArgb(180, 60, 60),
                            ForeColor = Color.White,
                            Location = new Point(card.Width - 120, 45)
                        };

                        int supplyId = Convert.ToInt32(reader["id"]);
                        btnEdit.Click += (s, e) => EditSupply(supplyId);
                        btnDelete.Click += (s, e) => DeleteSupply(supplyId);

                        // Добавляем элементы на карточку
                        card.Controls.Add(lblDate);
                        card.Controls.Add(lblSupplier);
                        card.Controls.Add(lblDetails);
                        card.Controls.Add(lblPlaces);
                        card.Controls.Add(btnEdit);
                        card.Controls.Add(btnDelete);

                        flowLayoutSupplies.Controls.Add(card);
                    }
                }
            }
        }

        private void EditSupply(int id)
        {
            var form = new SupplyForm(id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadSupplies();
            }
        }

        private void DeleteSupply(int id)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить эту поставку?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SQLiteConnection(ConnectionString))
                    {
                        connection.Open();
                        using (var command = new SQLiteCommand(
                            "DELETE FROM supplies WHERE id = @id", connection))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            command.ExecuteNonQuery();
                        }
                    }
                    
                    MessageBox.Show("Поставка успешно удалена", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LoadSupplies();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении поставки: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddClient()
        {
            var form = new ClientForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadClients();
        }

        private void AddSupply()
        {
            var form = new SupplyForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadSupplies();
        }

        private void InitializeHomePanel()
        {
            panelHome.Controls.Clear();
            var contentContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 30, 40, 30),
                BackColor = Color.MidnightBlue
            };
            panelHome.Controls.Add(contentContainer);

            // --- Блок: Статистика за прошлый день ---
            var blockYesterday = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                Padding = new Padding(0, 0, 0, 20)
            };
            if (lblBlockYesterdayTitle == null)
                lblBlockYesterdayTitle = new Label { Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0) };
            if (lblYesterdayPasses == null)
                lblYesterdayPasses = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 35) };
            if (lblYesterdayVacation == null)
                lblYesterdayVacation = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 60) };
            if (lblYesterdaySick == null)
                lblYesterdaySick = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 85) };
            blockYesterday.Controls.Add(lblBlockYesterdayTitle);
            blockYesterday.Controls.Add(lblYesterdayPasses);
            blockYesterday.Controls.Add(lblYesterdayVacation);
            blockYesterday.Controls.Add(lblYesterdaySick);
            contentContainer.Controls.Add(blockYesterday);

            // --- Блок: Статистика на сегодня ---
            var blockToday = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                Padding = new Padding(0, 0, 0, 20)
            };
            if (lblBlockTodayTitle == null)
                lblBlockTodayTitle = new Label { Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0) };
            if (lblTotalEmployees == null)
                lblTotalEmployees = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 35) };
            if (lblTotalPasses == null)
                lblTotalPasses = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 60) };
            if (lblVacation == null)
                lblVacation = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 85) };
            if (lblSick == null)
                lblSick = new Label { Font = new Font("Segoe UI", 14F), ForeColor = Color.Gainsboro, AutoSize = true, Location = new Point(0, 110) };
            blockToday.Controls.Add(lblBlockTodayTitle);
            blockToday.Controls.Add(lblTotalEmployees);
            blockToday.Controls.Add(lblTotalPasses);
            blockToday.Controls.Add(lblVacation);
            blockToday.Controls.Add(lblSick);
            contentContainer.Controls.Add(blockToday);

            // --- Приветствие и пользователь (внизу, одной строкой) ---
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40
            };
            var lblUser = new Label
            {
                Text = $"Добро пожаловать в систему учета GazProm",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            bottomPanel.Controls.Add(lblUser);
            contentContainer.Controls.Add(bottomPanel);
        }

        private void InitializeEmployeesPanel()
        {
            panelEmployees.Controls.Clear();
            // Верхняя панель с кнопками и поиском
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 10, 10, 10)
            };
            btnAddEmployee = new Button
            {
                Text = "Добавить",
                Width = 120,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 40, 80),
                ForeColor = Color.White
            };
            btnAddEmployee.Click += (s, e) => AddEmployee();
            txtSearchEmployee = new TextBox
            {
                Width = 200,
                Height = 30,
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.FromArgb(30, 30, 70),
                ForeColor = Color.White
            };
            btnSearch = new Button
            {
                Text = "Поиск",
                Width = 80,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 40, 80),
                ForeColor = Color.White
            };
            btnSearch.Click += (s, e) => LoadEmployees(txtSearchEmployee.Text);
            btnAddEmployee.Location = new Point(0, 0);
            txtSearchEmployee.Location = new Point(140, 0);
            btnSearch.Location = new Point(360, 0);
            topPanel.Controls.Add(btnAddEmployee);
            topPanel.Controls.Add(txtSearchEmployee);
            topPanel.Controls.Add(btnSearch);

            // Контейнер для списка сотрудников
            flowLayoutEmployees = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 30, 70),
                Padding = new Padding(10)
            };
            // Сначала список, потом верхняя панель!
            panelEmployees.Controls.Add(flowLayoutEmployees);
            panelEmployees.Controls.Add(topPanel);
        }

        private void InitializePassesPanel()
        {
            // Создаем контейнер для содержимого
            var contentContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 0, 20, 20)
            };
            panelPasses.Controls.Add(contentContainer);

            // Верхняя панель с кнопкой сохранения
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(0, 10, 20, 10), // справа отступ
                BackColor = Color.FromArgb(30, 30, 70)
            };
            var btnSavePasses = new Button
            {
                Text = "Сохранить",
                Width = 120,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 40, 80),
                ForeColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnSavePasses.Location = new Point(topPanel.Width - btnSavePasses.Width - 20, 10);
            btnSavePasses.Click += (s, e) => SavePassesChanges();
            topPanel.Resize += (s, e) => btnSavePasses.Left = topPanel.Width - btnSavePasses.Width - 20;
            topPanel.Controls.Add(btnSavePasses);
            contentContainer.Controls.Add(topPanel);

            // Создаем FlowLayoutPanel для пропусков
            panelPassesContent = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(30, 30, 70),
                Padding = new Padding(0),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            contentContainer.Controls.Add(panelPassesContent);
        }

        private void AddEmployee()
        {
            var employeeForm = new EmployeeForm();
            if (employeeForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
                UpdateHomeStats();
            }
        }
    }
} 