using System.Windows.Forms;

namespace Pstman
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void ClientButton_Click(object sender, System.EventArgs e)
        {
            ClientForm ClientForm = new ClientForm();
            ClientForm.ShowDialog();
        }

        private void PostalWorkersButton_Click(object sender, System.EventArgs e)
        {
            PostalWorkersForm PostalWorkersForm = new PostalWorkersForm();
            PostalWorkersForm.ShowDialog();
        }

        private void PublicationsButton_Click(object sender, System.EventArgs e)
        {
            PublicationsForm PublicationsForm = new PublicationsForm();
            PublicationsForm.ShowDialog();
        }

        private void DeliveriesButton_Click(object sender, System.EventArgs e)
        {
            DeliveriesForm DeliveriesForm = new DeliveriesForm();
            DeliveriesForm.ShowDialog();
        }

        private void SubscriptionsButton_Click(object sender, System.EventArgs e)
        {
            SubscriptionsForm SubscriptionsForm = new SubscriptionsForm();
            SubscriptionsForm.ShowDialog();
        }

        private void MainForm_Load(object sender, System.EventArgs e)
        {
            var db = new DB();
            bool isConnected = db.TestConnection();

            if (!isConnected)
            {
                MessageBox.Show("Ошибка подключения к базе данных!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, System.EventArgs e)
        {
            ReportsForm ReportsForm = new ReportsForm();
            ReportsForm.ShowDialog();
        }

        private void button7_Click(object sender, System.EventArgs e)
        {
            LogForm LogForm = new LogForm();
            LogForm.ShowDialog();
        }
    }
}
