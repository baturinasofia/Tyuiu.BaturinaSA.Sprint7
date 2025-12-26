using Tyuiu.BaturinaSA.Sprint7.V8.Lib;
namespace Tyuiu.BaturinaSA.Sprint7.V8
{
    public partial class FormMain_BSA : Form
    {
        public FormMain_BSA()
        {
            InitializeComponent();
            driverManager = new DriverManager();
            csvManager = new CSVManager();
        }
        private DriverManager driverManager;
        private CSVManager csvManager;
        private void UpdateDataGridView()
        {
            if (driverManager.Drivers != null)
            {
                dataGridViewDrivers_BSA.DataSource = null;
                dataGridViewDrivers_BSA.DataSource = driverManager.Drivers;
                dataGridViewDrivers_BSA.Refresh();
            }
        }

        private void LoadDataFromCSV()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*",
                Title = "Загрузить данные водителей"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var drivers = csvManager.LoadFromCSV(openFileDialog.FileName);
                    driverManager.Drivers.Clear();
                    foreach (var driver in drivers)
                    {
                        driverManager.AddDriver(driver);
                    }
                    UpdateDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void groupBoxTap_BSA_Enter(object sender, EventArgs e)
        {

        }

        private void buttonLoadDriver_BSA_Click(object sender, EventArgs e)
        {
            LoadDataFromCSV();
        }

        private void buttonSaveDriver_BSA_Click(object sender, EventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*",
                Title = "Сохранить данные водителей"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    csvManager.SaveToCSV(driverManager.Drivers, saveFileDialog.FileName);
                    MessageBox.Show("Данные успешно сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonAddDriver_BSA_Click(object sender, EventArgs e)
        {
            FormAbout formInput = new FormAbout();
            if (formInput.ShowDialog() == DialogResult.OK)
            {
                driverManager.AddDriver(formInput.Driver);
                UpdateDataGridView();
            }
        }

        private void buttonEditDriver_BSA_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers_BSA.SelectedRows.Count > 0)
            {
                Driver selectedDriver = (Driver)dataGridViewDrivers_BSA.SelectedRows[0].DataBoundItem;
                FormAbout formInput = new FormInput(selectedDriver);
                if (formInput.ShowDialog() == DialogResult.OK)
                {
                    driverManager.EditDriver(formInput.Driver);
                    UpdateDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Выберите водителя для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearchDriver_BSA_Click(object sender, EventArgs e)
        {
            string searchTerm = textBoxSearch_BSA.Text;
            var results = driverManager.SearchDrivers(searchTerm);
            dataGridViewDrivers_BSA.DataSource = results;
        }

        private void buttonFilterDriver_BSA_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxMinExperience_BSA.Text, out int minExperience) &&
       int.TryParse(textBoxMaxExperience_BSA.Text, out int maxExperience))
            {
                var filteredDrivers = driverManager.FilterDriversByExperience(minExperience, maxExperience);
                dataGridViewDrivers_BSA.DataSource = filteredDrivers;
            }
            else
            {
                MessageBox.Show("Введите корректные значения стажа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSortDriver_BSA_Click(object sender, EventArgs e)
        {
            driverManager.SortDriversBySalary();
            UpdateDataGridView();
        }

        private void buttonStatistics_BSA_Click(object sender, EventArgs e)
        {
            var stats = driverManager.GetStatistics();
            textBoxStatistics_BSA.Text = $"Всего водителей: {stats.Count}, Общая зарплата: {stats.TotalSalary:C}, Средняя зарплата: {stats.AverageSalary:C}, Мин. зарплата: {stats.MinSalary:C}, Макс. зарплата: {stats.MaxSalary:C}";
        }

        private void buttonAbout_BSA_Click(object sender, EventArgs e)
        {
            FormInput formAbout = new FormInput();
            formAbout.ShowDialog();
        }

        private void textBoxStatistics_BSA_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewDrivers_BSA_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonDeleteDriver_BSA_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers_BSA.SelectedRows.Count > 0)
            {
                Driver selectedDriver = (Driver)dataGridViewDrivers_BSA.SelectedRows[0].DataBoundItem;
                driverManager.DeleteDriver(selectedDriver.TabNumber);
                UpdateDataGridView();
            }
            else
            {
                MessageBox.Show("Выберите водителя для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
