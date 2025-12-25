using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pstman
{
    public partial class DeliveriesForm : Form
    {
        private DeliveryManager deliveryManager;
        private int currentDeliveryId = -1;
        private int selectedPublicationId = -1;

        public DeliveriesForm()
        {
            InitializeComponent();
            deliveryManager = new DeliveryManager();
            LoadAllData();
            SetupComboBox();
        }

        private void SetupComboBox()
        {
            comboBox1.Items.Clear();
            var statuses = deliveryManager.GetDeliveryStatuses(); // Теперь только "Заказано" и "Поступило"
            foreach (var status in statuses)
            {
                comboBox1.Items.Add(status);
            }
            comboBox1.SelectedIndex = 0;
        }

        private void LoadAllData()
        {
            LoadDeliveries();
            LoadPublications();
            ClearFields();
        }

        private void LoadDeliveries()
        {
            deliveryManager.FillDeliveriesDataGridView(dataGridView1);
        }

        private void LoadPublications()
        {
            deliveryManager.FillPublicationsDataGridView(dataGridView2);
        }

        private void ClearFields()
        {
            currentDeliveryId = -1;
            selectedPublicationId = -1;
            textBox1.Text = "";
            numericUpDown1.Value = 1;
            dateTimePicker1.Value = DateTime.Now;
            comboBox1.SelectedIndex = 0;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                currentDeliveryId = Convert.ToInt32(row.Cells["Id"]?.Value ?? -1);
                selectedPublicationId = Convert.ToInt32(row.Cells["PublicationId"]?.Value ?? -1);
                textBox1.Text = row.Cells["PublicationTitle"]?.Value?.ToString() ?? "";

                if (row.Cells["OrderDate"]?.Value != null) // ИЗМЕНЕНО: было DeliveryDate
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["OrderDate"].Value); // ИЗМЕНЕНО

                if (row.Cells["Quantity"]?.Value != null)
                    numericUpDown1.Value = Convert.ToInt32(row.Cells["Quantity"].Value);

                if (row.Cells["Status"]?.Value != null)
                {
                    string status = row.Cells["Status"].Value.ToString();
                    int index = comboBox1.Items.IndexOf(status);
                    if (index >= 0)
                        comboBox1.SelectedIndex = index;
                }

                if (selectedPublicationId > 0)
                {
                    foreach (DataGridViewRow pubRow in dataGridView2.Rows)
                    {
                        if (Convert.ToInt32(pubRow.Cells["Id"].Value) == selectedPublicationId)
                        {
                            pubRow.Selected = true;
                            dataGridView2.FirstDisplayedScrollingRowIndex = pubRow.Index;
                            break;
                        }
                    }
                }
            }
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView2.SelectedRows[0];
                selectedPublicationId = Convert.ToInt32(row.Cells["Id"]?.Value ?? -1);
                textBox1.Text = row.Cells["Title"]?.Value?.ToString() ?? "";
            }
        }

        private bool ValidateFields()
        {
            if (selectedPublicationId <= 0)
            {
                MessageBox.Show("Выберите издание", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView2.Focus();
                return false;
            }

            // ИЗМЕНЕНО: Дата заказа может быть в будущем (для предзаказов)
            // Но обычно заказ оформляется сегодня или в прошлом

            if (dateTimePicker1.Value > DateTime.Now.AddDays(7))
            {
                DialogResult result = MessageBox.Show(
                    "Дата заказа слишком далеко в будущем. Вы уверены, что хотите установить такую дату?",
                    "Подтверждение даты",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    dateTimePicker1.Focus();
                    return false;
                }
            }

            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Выберите статус", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }

            // ДОПОЛНИТЕЛЬНАЯ ПРОВЕРКА: Если статус "Поступило", проверяем дату
            if (comboBox1.Text == "Поступило" && dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("Дата поступления не может быть в будущем", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Focus();
                return false;
            }

            return true;
        }

        private Delivery GetDeliveryFromFields()
        {
            return new Delivery(
                currentDeliveryId,
                selectedPublicationId,
                textBox1.Text.Trim(),
                GetPublicationType(selectedPublicationId),
                dateTimePicker1.Value,
                (int)numericUpDown1.Value,
                comboBox1.Text
            );
        }

        private string GetPublicationType(int publicationId)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (Convert.ToInt32(row.Cells["Id"].Value) == publicationId)
                {
                    return row.Cells["Type"]?.Value?.ToString() ?? "";
                }
            }
            return "";
        }

        // Кнопка Добавить
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            Delivery newDelivery = GetDeliveryFromFields();

            // ОСОБОЕ СООБЩЕНИЕ ДЛЯ РАЗНЫХ СТАТУСОВ
            string message = comboBox1.Text == "Заказано" ?
                $"Добавить новый заказ?\n\n" :
                $"Добавить новое поступление?\n\n";

            message += $"Издание: {newDelivery.PublicationTitle}\n" +
                      $"Дата: {newDelivery.OrderDate:dd.MM.yyyy}\n" +
                      $"Количество: {newDelivery.Quantity} шт.\n" +
                      $"Статус: {newDelivery.Status}";

            if (comboBox1.Text == "Поступило")
            {
                message += "\n\nВнимание: При статусе 'Поступило' количество будет добавлено на склад!";
            }

            DialogResult result = MessageBox.Show(
                message,
                "Подтверждение добавления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (deliveryManager.AddDelivery(newDelivery))
                {
                    MessageBox.Show(comboBox1.Text == "Заказано" ?
                        "Заказ успешно добавлен" : "Поступление успешно добавлено",
                        "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
        }

        // Кнопка Изменить 
        private void button2_Click(object sender, EventArgs e)
        {
            if (currentDeliveryId <= 0)
            {
                MessageBox.Show("Выберите поставку/заказ для изменения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFields())
                return;

            Delivery deliveryToUpdate = GetDeliveryFromFields();

            string message = $"Вы уверены, что хотите изменить данные?\n\n" +
                           $"Издание: {deliveryToUpdate.PublicationTitle}\n" +
                           $"Дата: {deliveryToUpdate.OrderDate:dd.MM.yyyy}\n" +
                           $"Количество: {deliveryToUpdate.Quantity} шт.\n" +
                           $"Статус: {deliveryToUpdate.Status}";

            if (comboBox1.Text == "Поступило")
            {
                message += "\n\nВнимание: При статусе 'Поступило' количество будет добавлено на склад!";
            }

            DialogResult result = MessageBox.Show(
                message,
                "Подтверждение изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (deliveryManager.UpdateDelivery(deliveryToUpdate))
                {
                    MessageBox.Show("Данные успешно обновлены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
        }

        // Кнопка Удалить
        private void button3_Click(object sender, EventArgs e)
        {
            if (currentDeliveryId <= 0)
            {
                MessageBox.Show("Выберите поставку/заказ для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ПРЕДУПРЕЖДЕНИЕ В ЗАВИСИМОСТИ ОТ СТАТУСА
            string warningMessage = "Вы уверены, что хотите удалить эту ";

            // Проверяем статус текущей выбранной записи
            DataGridViewRow row = dataGridView1.SelectedRows[0];
            string currentStatus = row.Cells["Status"]?.Value?.ToString() ?? "";

            if (currentStatus == "Поступило")
            {
                warningMessage += "поставку?\n\nВнимание: При удалении поступления количество будет убрано со склада!";
            }
            else
            {
                warningMessage += "запись о заказе?";
            }

            DialogResult result = MessageBox.Show(
                warningMessage,
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (deliveryManager.DeleteDelivery(currentDeliveryId))
                {
                    MessageBox.Show("Запись успешно удалена", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
        }

        // НОВАЯ КНОПКА: Автоматическое обновление статусов
        private void btnAutoUpdate_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Автоматически обновить статусы заказов?\n\n" +
                "Заказы, оформленные неделю назад или ранее, будут переведены в статус 'Поступило'.\n" +
                "При этом количество будет добавлено на склад соответствующих изданий.",
                "Автоматическое обновление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                deliveryManager.AutoUpdateDeliveredStatus();
                MessageBox.Show("Статусы успешно обновлены", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDeliveries();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
        !Regex.IsMatch(e.KeyChar.ToString(), @"[а-яА-Яa-zA-Z]"))
            {
                e.Handled = true;
            }
        }
    }
}