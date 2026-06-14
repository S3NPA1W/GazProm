using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace GazProm
{
    public partial class SupplyForm : Form
    {
        private int? supplyId = null;
        private const string ConnectionString = "Data Source=GazProm.db;Version=3;";
        private DateTimePicker dtpDeliveryDate;

        public SupplyForm()
        {
            InitializeComponent();
            StyleForm();
        }

        public SupplyForm(int id) : this()
        {
            supplyId = id;
            LoadSupplyData();
        }

        private void StyleForm()
        {
            this.BackColor = Color.MidnightBlue;
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(520, 480);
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

        private void LoadSupplyData()
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand("SELECT * FROM supplies WHERE id = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", supplyId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dtpDeliveryDate.Value = DateTime.Parse(reader["delivery_date"].ToString());
                            txtSupplier.Text = reader["supplier"].ToString();
                            txtVolume.Text = reader["volume"].ToString();
                            txtCost.Text = reader["cost"].ToString();
                            txtShipmentPlace.Text = reader["shipment_place"].ToString();
                            txtReceiptPlace.Text = reader["receipt_place"].ToString();
                            cmbStatus.SelectedItem = reader["status"].ToString();
                        }
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplier.Text))
            {
                MessageBox.Show("Заполните обязательные поля: дата поставки и поставщик", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO supplies (delivery_date, supplier, volume, cost, shipment_place, receipt_place, status) VALUES (@delivery_date, @supplier, @volume, @cost, @shipment_place, @receipt_place, @status)";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@delivery_date", dtpDeliveryDate.Value.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@supplier", txtSupplier.Text.Trim());
                        command.Parameters.AddWithValue("@volume", double.TryParse(txtVolume.Text, out double v) ? v : 0);
                        command.Parameters.AddWithValue("@cost", double.TryParse(txtCost.Text, out double c) ? c : 0);
                        command.Parameters.AddWithValue("@shipment_place", txtShipmentPlace.Text.Trim());
                        command.Parameters.AddWithValue("@receipt_place", txtReceiptPlace.Text.Trim());
                        command.Parameters.AddWithValue("@status", cmbStatus.SelectedItem?.ToString() ?? "");
                        command.ExecuteNonQuery();
                    }
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении поставки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InitializeComponent()
        {
            this.lblDeliveryDate = new Label();
            this.dtpDeliveryDate = new DateTimePicker();
            this.lblSupplier = new Label();
            this.txtSupplier = new TextBox();
            this.lblVolume = new Label();
            this.txtVolume = new TextBox();
            this.lblCost = new Label();
            this.txtCost = new TextBox();
            this.lblShipmentPlace = new Label();
            this.txtShipmentPlace = new TextBox();
            this.lblReceiptPlace = new Label();
            this.txtReceiptPlace = new TextBox();
            this.lblStatus = new Label();
            this.cmbStatus = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            int labelX = 30;
            int fieldX = 200;
            int startY = 30;
            int fieldWidth = 250;
            int rowHeight = 40;

            // Дата поставки
            this.lblDeliveryDate.Text = "Дата поставки:";
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Location = new Point(labelX, startY);
            this.dtpDeliveryDate.Width = fieldWidth;
            this.dtpDeliveryDate.Location = new Point(fieldX, startY);
            this.dtpDeliveryDate.Format = DateTimePickerFormat.Short;

            // Поставщик
            startY += rowHeight;
            this.lblSupplier.Text = "Поставщик:";
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new Point(labelX, startY);
            this.txtSupplier.Width = fieldWidth;
            this.txtSupplier.Location = new Point(fieldX, startY);

            // Объем поставки
            startY += rowHeight;
            this.lblVolume.Text = "Объем поставки:";
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new Point(labelX, startY);
            this.txtVolume.Width = fieldWidth;
            this.txtVolume.Location = new Point(fieldX, startY);

            // Стоимость
            startY += rowHeight;
            this.lblCost.Text = "Стоимость:";
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new Point(labelX, startY);
            this.txtCost.Width = fieldWidth;
            this.txtCost.Location = new Point(fieldX, startY);

            // Место отгрузки
            startY += rowHeight;
            this.lblShipmentPlace.Text = "Место отгрузки:";
            this.lblShipmentPlace.AutoSize = true;
            this.lblShipmentPlace.Location = new Point(labelX, startY);
            this.txtShipmentPlace.Width = fieldWidth;
            this.txtShipmentPlace.Location = new Point(fieldX, startY);

            // Место получения
            startY += rowHeight;
            this.lblReceiptPlace.Text = "Место получения:";
            this.lblReceiptPlace.AutoSize = true;
            this.lblReceiptPlace.Location = new Point(labelX, startY);
            this.txtReceiptPlace.Width = fieldWidth;
            this.txtReceiptPlace.Location = new Point(fieldX, startY);

            // Статус
            startY += rowHeight;
            this.lblStatus.Text = "Статус:";
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(labelX, startY);
            this.cmbStatus.Width = fieldWidth;
            this.cmbStatus.Location = new Point(fieldX, startY);
            this.cmbStatus.Items.AddRange(new string[] { "Получено", "В доставке" });
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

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

            this.Controls.Add(this.lblDeliveryDate);
            this.Controls.Add(this.dtpDeliveryDate);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.txtSupplier);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.txtVolume);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.lblShipmentPlace);
            this.Controls.Add(this.txtShipmentPlace);
            this.Controls.Add(this.lblReceiptPlace);
            this.Controls.Add(this.txtReceiptPlace);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblDeliveryDate;
        private TextBox txtDeliveryDate;
        private Label lblSupplier;
        private TextBox txtSupplier;
        private Label lblVolume;
        private TextBox txtVolume;
        private Label lblCost;
        private TextBox txtCost;
        private Label lblShipmentPlace;
        private TextBox txtShipmentPlace;
        private Label lblReceiptPlace;
        private TextBox txtReceiptPlace;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;
    }
} 