using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace GazProm
{
    public partial class ClientForm : Form
    {
        private int? clientId = null;
        private const string ConnectionString = "Data Source=GazProm.db;Version=3;";

        public ClientForm()
        {
            InitializeComponent();
            StyleForm();
        }

        public ClientForm(int id) : this()
        {
            clientId = id;
            LoadClientData();
        }

        private void StyleForm()
        {
            this.BackColor = Color.MidnightBlue;
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(500, 420);
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox txtBox)
                {
                    txtBox.BackColor = Color.FromArgb(45, 45, 85);
                    txtBox.ForeColor = Color.White;
                    txtBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = Color.FromArgb(45, 45, 85);
                    cmb.ForeColor = Color.White;
                    cmb.FlatStyle = FlatStyle.Flat;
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

        private void LoadClientData()
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand("SELECT * FROM clients WHERE id = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", clientId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtOrganisation.Text = reader["organisation"].ToString();
                            cmbClientType.SelectedItem = reader["client_type"].ToString();
                            txtAdress.Text = reader["adress"].ToString();
                            txtNumber.Text = reader["number"].ToString();
                            txtVolume.Text = reader["volume"].ToString();
                            txtDebt.Text = reader["debt"].ToString();
                        }
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrganisation.Text) || cmbClientType.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните обязательные поля: название организации и тип потребителя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO clients (organisation, client_type, adress, number, volume, debt) VALUES (@organisation, @client_type, @adress, @number, @volume, @debt)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@organisation", txtOrganisation.Text.Trim());
                        command.Parameters.AddWithValue("@client_type", cmbClientType.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@adress", txtAdress.Text.Trim());
                        command.Parameters.AddWithValue("@number", txtNumber.Text.Trim());
                        command.Parameters.AddWithValue("@volume", double.TryParse(txtVolume.Text, out double v) ? v : 0);
                        command.Parameters.AddWithValue("@debt", double.TryParse(txtDebt.Text, out double d) ? d : 0);
                        command.ExecuteNonQuery();
                    }
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении клиента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InitializeComponent()
        {
            this.lblOrganisation = new Label();
            this.txtOrganisation = new TextBox();
            this.lblClientType = new Label();
            this.cmbClientType = new ComboBox();
            this.lblAdress = new Label();
            this.txtAdress = new TextBox();
            this.lblNumber = new Label();
            this.txtNumber = new TextBox();
            this.lblVolume = new Label();
            this.txtVolume = new TextBox();
            this.lblDebt = new Label();
            this.txtDebt = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            int labelX = 30;
            int fieldX = 180;
            int startY = 30;
            int fieldWidth = 250;
            int rowHeight = 40;

            // Название организации
            this.lblOrganisation.Text = "Название организации:";
            this.lblOrganisation.AutoSize = true;
            this.lblOrganisation.Location = new Point(labelX, startY);
            this.txtOrganisation.Width = fieldWidth;
            this.txtOrganisation.Location = new Point(fieldX, startY);

            // Тип потребителя
            startY += rowHeight;
            this.lblClientType.Text = "Тип потребителя:";
            this.lblClientType.AutoSize = true;
            this.lblClientType.Location = new Point(labelX, startY);
            this.cmbClientType.Width = fieldWidth;
            this.cmbClientType.Location = new Point(fieldX, startY);
            this.cmbClientType.Items.AddRange(new string[] { "Юр. лицо", "Физ. лицо" });
            this.cmbClientType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Адрес
            startY += rowHeight;
            this.lblAdress.Text = "Адрес:";
            this.lblAdress.AutoSize = true;
            this.lblAdress.Location = new Point(labelX, startY);
            this.txtAdress.Width = fieldWidth;
            this.txtAdress.Location = new Point(fieldX, startY);

            // Номер
            startY += rowHeight;
            this.lblNumber.Text = "Номер:";
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new Point(labelX, startY);
            this.txtNumber.Width = fieldWidth;
            this.txtNumber.Location = new Point(fieldX, startY);

            // Объем газопотребления
            startY += rowHeight;
            this.lblVolume.Text = "Объем газопотребления:";
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new Point(labelX, startY);
            this.txtVolume.Width = fieldWidth;
            this.txtVolume.Location = new Point(fieldX, startY);

            // Задолженность
            startY += rowHeight;
            this.lblDebt.Text = "Задолженность:";
            this.lblDebt.AutoSize = true;
            this.lblDebt.Location = new Point(labelX, startY);
            this.txtDebt.Width = fieldWidth;
            this.txtDebt.Location = new Point(fieldX, startY);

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

            this.Controls.Add(this.lblOrganisation);
            this.Controls.Add(this.txtOrganisation);
            this.Controls.Add(this.lblClientType);
            this.Controls.Add(this.cmbClientType);
            this.Controls.Add(this.lblAdress);
            this.Controls.Add(this.txtAdress);
            this.Controls.Add(this.lblNumber);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.txtVolume);
            this.Controls.Add(this.lblDebt);
            this.Controls.Add(this.txtDebt);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblOrganisation;
        private TextBox txtOrganisation;
        private Label lblClientType;
        private ComboBox cmbClientType;
        private Label lblAdress;
        private TextBox txtAdress;
        private Label lblNumber;
        private TextBox txtNumber;
        private Label lblVolume;
        private TextBox txtVolume;
        private Label lblDebt;
        private TextBox txtDebt;
        private Button btnSave;
        private Button btnCancel;
    }
} 