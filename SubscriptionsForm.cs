using System;
using System.Windows.Forms;

namespace Pstman
{
    public partial class SubscriptionsForm : Form
    {
        private SubscriptionManager subscriptionManager;
        private int currentSubscriptionId = -1;
        private int selectedClientId = -1;
        private int selectedPublicationId = -1;
        private int selectedWorkerId = -1;

        public SubscriptionsForm()
        {
            InitializeComponent();
            subscriptionManager = new SubscriptionManager();
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadSubscriptions();
            LoadClients();
            LoadPublications();
            LoadPostalWorkers();
            ClearFields();
        }

        private void LoadSubscriptions()
        {
            subscriptionManager.FillSubscriptionsDataGridView(dataGridView2);
        }

        private void LoadClients()
        {
            subscriptionManager.FillClientsDataGridView(dataGridView3);
        }

        private void LoadPublications()
        {
            subscriptionManager.FillPublicationsDataGridView(dataGridView4);
        }

        private void LoadPostalWorkers()
        {
            subscriptionManager.FillPostalWorkersDataGridView(dataGridView5);
        }

        private void ClearFields()
        {
            currentSubscriptionId = -1;
            selectedClientId = -1;
            selectedPublicationId = -1;
            selectedWorkerId = -1;

            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            dateTimePicker3.Value = DateTime.Now;
            dateTimePicker4.Value = DateTime.Now.AddMonths(6);
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView2.SelectedRows[0];

                currentSubscriptionId = Convert.ToInt32(row.Cells["Id"]?.Value ?? -1);
                selectedClientId = Convert.ToInt32(row.Cells["ClientId"]?.Value ?? -1);
                selectedPublicationId = Convert.ToInt32(row.Cells["PublicationId"]?.Value ?? -1);
                selectedWorkerId = Convert.ToInt32(row.Cells["WorkerId"]?.Value ?? -1);

                textBox2.Text = row.Cells["ClientName"]?.Value?.ToString() ?? "";
                textBox3.Text = row.Cells["PublicationTitle"]?.Value?.ToString() ?? "";
                textBox4.Text = row.Cells["WorkerName"]?.Value?.ToString() ?? "";

                if (row.Cells["StartDate"]?.Value != null)
                    dateTimePicker3.Value = Convert.ToDateTime(row.Cells["StartDate"].Value);
                if (row.Cells["EndDate"]?.Value != null)
                    dateTimePicker4.Value = Convert.ToDateTime(row.Cells["EndDate"].Value);
            }
        }

        private void dataGridView3_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView3.SelectedRows[0];
                selectedClientId = Convert.ToInt32(row.Cells["Id"]?.Value ?? -1);

                string lastName = row.Cells["LastName"]?.Value?.ToString() ?? "";
                string firstName = row.Cells["FirstName"]?.Value?.ToString() ?? "";
                string middleName = row.Cells["MiddleName"]?.Value?.ToString() ?? "";
                textBox2.Text = $"{lastName} {firstName} {middleName}";
            }
        }

        private void dataGridView4_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView4.SelectedRows[0];
                selectedPublicationId = Convert.ToInt32(row.Cells["Id"]?.Value ?? -1);
                textBox3.Text = row.Cells["Title"]?.Value?.ToString() ?? "";
            }
        }

        private void dataGridView5_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView5.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView5.SelectedRows[0];
                selectedWorkerId = Convert.ToInt32(row.Cells["Id"]?.Value ?? -1);

                string lastName = row.Cells["LastName"]?.Value?.ToString() ?? "";
                string firstName = row.Cells["FirstName"]?.Value?.ToString() ?? "";
                string middleName = row.Cells["MiddleName"]?.Value?.ToString() ?? "";
                textBox4.Text = $"{lastName} {firstName} {middleName}";
            }
        }

        private bool ValidateFields()
        {
            if (selectedClientId <= 0)
            {
                MessageBox.Show("Выберите клиента", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView3.Focus();
                return false;
            }

            if (selectedPublicationId <= 0)
            {
                MessageBox.Show("Выберите издание", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView4.Focus();
                return false;
            }

            if (selectedWorkerId <= 0)
            {
                MessageBox.Show("Выберите почтальона", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dataGridView5.Focus();
                return false;
            }

            if (dateTimePicker3.Value >= dateTimePicker4.Value)
            {
                MessageBox.Show("Дата окончания должна быть позже даты начала", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker4.Focus();
                return false;
            }

            if (dateTimePicker4.Value < DateTime.Now)
            {
                MessageBox.Show("Дата окончания не может быть в прошлом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker4.Focus();
                return false;
            }

            return true;
        }

        private Subscription GetSubscriptionFromFields()
        {
            return new Subscription(
                currentSubscriptionId,
                selectedClientId,
                selectedPublicationId,
                selectedWorkerId,
                dateTimePicker3.Value,
                dateTimePicker4.Value
            );
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            Subscription newSubscription = GetSubscriptionFromFields();

            DialogResult result = MessageBox.Show(
                $"Оформить новую подписку?\n\n" +
                $"Клиент: {textBox2.Text}\n" +
                $"Издание: {textBox3.Text}\n" +
                $"Почтальон: {textBox4.Text}\n" +
                $"Период: с {dateTimePicker3.Value:dd.MM.yyyy} по {dateTimePicker4.Value:dd.MM.yyyy}",
                "Подтверждение оформления подписки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (subscriptionManager.AddSubscription(newSubscription))
                {
                    MessageBox.Show("Подписка успешно оформлена", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (currentSubscriptionId <= 0)
            {
                MessageBox.Show("Выберите подписку для изменения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFields())
                return;

            Subscription subscriptionToUpdate = GetSubscriptionFromFields();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите изменить данные подписки?\n\n" +
                $"Клиент: {textBox2.Text}\n" +
                $"Издание: {textBox3.Text}\n" +
                $"Почтальон: {textBox4.Text}\n" +
                $"Период: с {dateTimePicker3.Value:dd.MM.yyyy} по {dateTimePicker4.Value:dd.MM.yyyy}",
                "Подтверждение изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (subscriptionManager.UpdateSubscription(subscriptionToUpdate))
                {
                    MessageBox.Show("Данные подписки успешно обновлены", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (currentSubscriptionId <= 0)
            {
                MessageBox.Show("Выберите подписку для удаления", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить эту подписку?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (subscriptionManager.DeleteSubscription(currentSubscriptionId))
                {
                    MessageBox.Show("Подписка успешно удалена", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllData();
                }
            }
        }

        private void SubscriptionsForm_Load(object sender, EventArgs e)
        {

        }
    }
}