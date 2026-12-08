using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace CustomerApp
{
    public partial class Form1 : Form
    {
        private List<Customer> customers;
        private const string FileName = "customers.xml";

        public Form1()
        {
            InitializeComponent();
            customers = new List<Customer>();
            UpdateListBox();
        }

        // ========== ДОБАВЛЕНИЕ ПОКУПАТЕЛЯ ==========
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string lastName = textBoxLastName.Text.Trim();
            string firstName = textBoxFirstName.Text.Trim();
            string middleName = textBoxMiddleName.Text.Trim();
            string address = textBoxAddress.Text.Trim();
            string cardNumber = textBoxCardNumber.Text.Trim();
            string bankAccount = textBoxBankAccount.Text.Trim();

            if (string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Заполните хотя бы фамилию и имя!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Customer newCustomer = new Customer(lastName, firstName, middleName,
                                                 address, cardNumber, bankAccount);
            customers.Add(newCustomer);

            // Очистка полей ввода
            textBoxLastName.Clear();
            textBoxFirstName.Clear();
            textBoxMiddleName.Clear();
            textBoxAddress.Clear();
            textBoxCardNumber.Clear();
            textBoxBankAccount.Clear();

            UpdateListBox();
            labelStatus.Text = $"Покупатель {newCustomer.FullName} добавлен";
        }

        // ========== СОРТИРОВКА ПО ИМЕНИ (алфавитный порядок) ==========
        private void btnSortByName_Click(object sender, EventArgs e)
        {
            customers = customers.OrderBy(c => c.FirstName).ToList();
            UpdateListBox();
            labelStatus.Text = "Список отсортирован по именам";
        }

        // ========== ПОИСК ПО ИМЕНИ ==========
        private void btnSearchByName_Click(object sender, EventArgs e)
        {
            string searchName = textBoxSearchName.Text.Trim();
            if (string.IsNullOrEmpty(searchName))
            {
                MessageBox.Show("Введите имя для поиска!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var found = customers.Where(c => c.FirstName.Equals(searchName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (found.Count > 0)
            {
                listBoxCustomers.Items.Clear();
                foreach (var c in found)
                    listBoxCustomers.Items.Add(c.ToString());
                labelStatus.Text = $"Найдено покупателей с именем '{searchName}': {found.Count}";
            }
            else
            {
                MessageBox.Show($"Покупателей с именем '{searchName}' не найдено",
                    "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                labelStatus.Text = "Ничего не найдено";
            }
        }

        // ========== ПОИСК ПО НОМЕРУ КАРТЫ ==========
        private void btnSearchByCard_Click(object sender, EventArgs e)
        {
            string searchCard = textBoxSearchCard.Text.Trim();
            if (string.IsNullOrEmpty(searchCard))
            {
                MessageBox.Show("Введите номер карты для поиска!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var found = customers.Where(c => c.CardNumber == searchCard).ToList();

            if (found.Count > 0)
            {
                listBoxCustomers.Items.Clear();
                foreach (var c in found)
                    listBoxCustomers.Items.Add(c.ToString());
                labelStatus.Text = $"Найдено покупателей с картой '{searchCard}': {found.Count}";
            }
            else
            {
                MessageBox.Show($"Покупателей с картой '{searchCard}' не найдено",
                    "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                labelStatus.Text = "Ничего не найдено";
            }
        }

        // ========== ФИЛЬТР ПО ДИАПАЗОНУ НОМЕРОВ КАРТ ==========
        private void btnFilterByCardRange_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(textBoxCardFrom.Text.Trim(), out long from) ||
                !long.TryParse(textBoxCardTo.Text.Trim(), out long to))
            {
                MessageBox.Show("Введите корректные числовые значения для диапазона!",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (from > to)
            {
                MessageBox.Show("Начало диапазона должно быть меньше или равно концу!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var filtered = customers.Where(c =>
            {
                if (long.TryParse(c.CardNumber, out long cardNum))
                    return cardNum >= from && cardNum <= to;
                return false;
            }).ToList();

            listBoxCustomers.Items.Clear();
            if (filtered.Count > 0)
            {
                foreach (var c in filtered)
                    listBoxCustomers.Items.Add(c.ToString());
                labelStatus.Text = $"Найдено покупателей в диапазоне [{from}..{to}]: {filtered.Count}";
            }
            else
            {
                MessageBox.Show($"В диапазоне [{from}..{to}] покупателей не найдено",
                    "Результат фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Information);
                labelStatus.Text = "Ничего не найдено";
            }
        }

        // ========== СОХРАНЕНИЕ В ФАЙЛ ==========
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
                using (FileStream fs = new FileStream(FileName, FileMode.Create))
                {
                    serializer.Serialize(fs, customers);
                }
                labelStatus.Text = $"Данные сохранены в {FileName}";
                MessageBox.Show($"Данные сохранены в файл:\n{Path.GetFullPath(FileName)}",
                    "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== ЗАГРУЗКА ИЗ ФАЙЛА ==========
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(FileName))
                {
                    MessageBox.Show("Файл не найден!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                XmlSerializer serializer = new XmlSerializer(typeof(List<Customer>));
                using (FileStream fs = new FileStream(FileName, FileMode.Open))
                {
                    List<Customer> loadedCustomers = (List<Customer>)serializer.Deserialize(fs);

                    // (!) Данные из файла ДОБАВЛЯЮТСЯ к существующему массиву (!)
                    customers.AddRange(loadedCustomers);

                    UpdateListBox();
                    labelStatus.Text = $"Загружено {loadedCustomers.Count} записей";
                    MessageBox.Show($"Загружено {loadedCustomers.Count} покупателей из файла",
                        "Загрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== ОЧИСТКА СПИСКА ==========
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистить весь список?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                customers.Clear();
                UpdateListBox();
                labelStatus.Text = "Список очищен";
            }
        }

        // ========== ОБНОВЛЕНИЕ ListBox ==========
        private void UpdateListBox()
        {
            listBoxCustomers.Items.Clear();
            foreach (var c in customers)
                listBoxCustomers.Items.Add(c.ToString());
        }
    }
}
