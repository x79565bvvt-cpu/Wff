using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BookDirectory
{
    public partial class Form1 : Form
    {
        // Компоненты данных
        private BindingSource bindingSource;
        private DataTable booksTable;

        // Контролы формы
        private DataGridView dgvBooks;
        private Panel detailPanel;
        private Panel filterPanel;
        private TextBox txtID, txtTitle, txtAuthor, txtYear, txtPrice;
        private Label lblID, lblTitle, lblAuthor, lblYear, lblPrice;
        private Button btnAdd, btnDelete, btnSave, btnCancel, btnSearch;
        private ComboBox cmbFilterType, cmbSortType;
        private TextBox txtSearchValue;
        private RadioButton radAscending, radDescending;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblRecordCount;
        private BindingNavigator bindingNavigator;

        public Form1()
        {
            CreateDataStructure();
            SetupUI();
            LoadSampleData();

            // ✅ Настройка колонок ПОСЛЕ загрузки данных
            ConfigureColumns();
        }

        private void CreateDataStructure()
        {
            // Создаем таблицу книг
            booksTable = new DataTable("Books");
            booksTable.Columns.Add("ID", typeof(int));
            booksTable.Columns.Add("Title", typeof(string));
            booksTable.Columns.Add("Author", typeof(string));
            booksTable.Columns.Add("Year", typeof(int));
            booksTable.Columns.Add("Price", typeof(decimal));

            // Устанавливаем первичный ключ
            booksTable.PrimaryKey = new DataColumn[] { booksTable.Columns["ID"] };

            // Создаем BindingSource
            bindingSource = new BindingSource();
            bindingSource.DataSource = booksTable;

            // Подписываемся на события
            bindingSource.ListChanged += BindingSource_ListChanged;
        }

        private void SetupUI()
        {
            this.Text = "Справочник книг";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ==================== ПАНЕЛЬ ФИЛЬТРАЦИИ ====================
            filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.LightSteelBlue,
                Padding = new Padding(10)
            };

            // Фильтр по полю
            Label lblFilter = new Label
            {
                Text = "Фильтр по:",
                Location = new Point(10, 15),
                Size = new Size(70, 25)
            };

            cmbFilterType = new ComboBox
            {
                Location = new Point(85, 15),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterType.Items.AddRange(new string[] { "Автор", "Год", "Название", "Цена" });
            cmbFilterType.SelectedIndex = 0;

            Label lblValue = new Label
            {
                Text = "Значение:",
                Location = new Point(215, 15),
                Size = new Size(70, 25)
            };

            txtSearchValue = new TextBox
            {
                Location = new Point(285, 15),
                Size = new Size(150, 25)
            };

            btnSearch = new Button
            {
                Text = "Применить фильтр",
                Location = new Point(445, 14),
                Size = new Size(120, 30),
                BackColor = Color.White,
                UseVisualStyleBackColor = false
            };
            btnSearch.Click += BtnSearch_Click;

            Button btnClearFilter = new Button
            {
                Text = "Сбросить фильтр",
                Location = new Point(575, 14),
                Size = new Size(120, 30),
                BackColor = Color.White,
                UseVisualStyleBackColor = false
            };
            btnClearFilter.Click += BtnClearFilter_Click;

            // Сортировка
            Label lblSort = new Label
            {
                Text = "Сортировка:",
                Location = new Point(10, 50),
                Size = new Size(70, 25)
            };

            cmbSortType = new ComboBox
            {
                Location = new Point(85, 48),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSortType.Items.AddRange(new string[] { "Название", "Цена", "Автор", "Год" });
            cmbSortType.SelectedIndex = 0;
            cmbSortType.SelectedIndexChanged += CmbSortType_SelectedIndexChanged;

            radAscending = new RadioButton
            {
                Text = "По возрастанию",
                Location = new Point(215, 48),
                Size = new Size(120, 25),
                Checked = true
            };
            radAscending.CheckedChanged += (s, e) => ApplySorting();

            radDescending = new RadioButton
            {
                Text = "По убыванию",
                Location = new Point(340, 48),
                Size = new Size(120, 25)
            };
            radDescending.CheckedChanged += (s, e) => ApplySorting();

            filterPanel.Controls.AddRange(new Control[] {
                lblFilter, cmbFilterType, lblValue, txtSearchValue, btnSearch, btnClearFilter,
                lblSort, cmbSortType, radAscending, radDescending
            });

            // ==================== DATAGRIDVIEW ====================
            dgvBooks = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = bindingSource,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };

            // ==================== ПАНЕЛЬ ДЕТАЛЕЙ ====================
            detailPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 180,
                BackColor = Color.LightGray,
                Padding = new Padding(15)
            };

            int yPos = 15;
            int xPos = 20;
            int labelWidth = 80;
            int controlWidth = 150;

            // ID
            lblID = new Label { Text = "ID:", Location = new Point(xPos, yPos), Size = new Size(labelWidth, 25) };
            txtID = new TextBox { Location = new Point(xPos + labelWidth, yPos), Size = new Size(controlWidth, 25), ReadOnly = true };

            // Название
            lblTitle = new Label { Text = "Название:", Location = new Point(xPos + labelWidth + controlWidth + 20, yPos), Size = new Size(labelWidth, 25) };
            txtTitle = new TextBox { Location = new Point(xPos + labelWidth + controlWidth + 20 + labelWidth, yPos), Size = new Size(controlWidth + 50, 25) };

            yPos += 35;

            // Автор
            lblAuthor = new Label { Text = "Автор:", Location = new Point(xPos, yPos), Size = new Size(labelWidth, 25) };
            txtAuthor = new TextBox { Location = new Point(xPos + labelWidth, yPos), Size = new Size(controlWidth, 25) };

            // Год
            lblYear = new Label { Text = "Год:", Location = new Point(xPos + labelWidth + controlWidth + 20, yPos), Size = new Size(labelWidth, 25) };
            txtYear = new TextBox { Location = new Point(xPos + labelWidth + controlWidth + 20 + labelWidth, yPos), Size = new Size(controlWidth, 25) };

            yPos += 35;

            // Цена
            lblPrice = new Label { Text = "Цена:", Location = new Point(xPos, yPos), Size = new Size(labelWidth, 25) };
            txtPrice = new TextBox { Location = new Point(xPos + labelWidth, yPos), Size = new Size(controlWidth, 25) };

            // Кнопки
            btnAdd = new Button
            {
                Text = "Добавить",
                Location = new Point(xPos + labelWidth + controlWidth + 100, yPos),
                Size = new Size(90, 30),
                BackColor = Color.LightGreen
            };
            btnAdd.Click += BtnAdd_Click;

            btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(xPos + labelWidth + controlWidth + 200, yPos),
                Size = new Size(90, 30),
                BackColor = Color.LightCoral
            };
            btnDelete.Click += BtnDelete_Click;

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(xPos + labelWidth + controlWidth + 300, yPos),
                Size = new Size(90, 30),
                BackColor = Color.LightBlue
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отменить",
                Location = new Point(xPos + labelWidth + controlWidth + 400, yPos),
                Size = new Size(90, 30),
                BackColor = Color.LightYellow
            };
            btnCancel.Click += BtnCancel_Click;

            detailPanel.Controls.AddRange(new Control[] {
                lblID, txtID, lblTitle, txtTitle,
                lblAuthor, txtAuthor, lblYear, txtYear,
                lblPrice, txtPrice, btnAdd, btnDelete, btnSave, btnCancel
            });

            // ==================== BINDING NAVIGATOR ====================
            bindingNavigator = new BindingNavigator(true);
            bindingNavigator.BindingSource = bindingSource;

            // ==================== STATUS STRIP ====================
            statusStrip = new StatusStrip();
            lblRecordCount = new ToolStripStatusLabel("Записей: 0");
            statusStrip.Items.Add(lblRecordCount);

            // ==================== ДОБАВЛЯЕМ ВСЕ КОНТРОЛЫ НА ФОРМУ ====================
            this.Controls.Add(dgvBooks);
            this.Controls.Add(detailPanel);
            this.Controls.Add(filterPanel);
            this.Controls.Add(bindingNavigator);
            this.Controls.Add(statusStrip);

            // Привязка детальных контролов
            BindDetailControls();
        }

        private void ConfigureColumns()
        {
            // ✅ Проверка, что колонки существуют
            if (dgvBooks.Columns == null || dgvBooks.Columns.Count == 0)
            {
                return;
            }

            // ✅ Настройка каждой колонки с проверкой существования
            if (dgvBooks.Columns.Contains("ID"))
            {
                dgvBooks.Columns["ID"].HeaderText = "ID";
                dgvBooks.Columns["ID"].Width = 50;
                dgvBooks.Columns["ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBooks.Columns.Contains("Title"))
            {
                dgvBooks.Columns["Title"].HeaderText = "Наименование";
                dgvBooks.Columns["Title"].Width = 200;
            }

            if (dgvBooks.Columns.Contains("Author"))
            {
                dgvBooks.Columns["Author"].HeaderText = "Автор";
                dgvBooks.Columns["Author"].Width = 150;
            }

            if (dgvBooks.Columns.Contains("Year"))
            {
                dgvBooks.Columns["Year"].HeaderText = "Год";
                dgvBooks.Columns["Year"].Width = 100;
                dgvBooks.Columns["Year"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBooks.Columns.Contains("Price"))
            {
                dgvBooks.Columns["Price"].HeaderText = "Цена";
                dgvBooks.Columns["Price"].Width = 100;
                dgvBooks.Columns["Price"].DefaultCellStyle.Format = "C2";
                dgvBooks.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void BindDetailControls()
        {
            // Привязка к BindingSource
            txtID.DataBindings.Add("Text", bindingSource, "ID");
            txtTitle.DataBindings.Add("Text", bindingSource, "Title");
            txtAuthor.DataBindings.Add("Text", bindingSource, "Author");
            txtYear.DataBindings.Add("Text", bindingSource, "Year");
            txtPrice.DataBindings.Add("Text", bindingSource, "Price", true,
                DataSourceUpdateMode.OnPropertyChanged, null, "C2");
        }

        private void LoadSampleData()
        {
            // Добавляем тестовые данные
            booksTable.Rows.Add(1, "Война и мир", "Лев Толстой", 1869, 850.50m);
            booksTable.Rows.Add(2, "Преступление и наказание", "Федор Достоевский", 1866, 620.00m);
            booksTable.Rows.Add(3, "Мастер и Маргарита", "Михаил Булгаков", 1967, 750.00m);
            booksTable.Rows.Add(4, "Анна Каренина", "Лев Толстой", 1877, 780.00m);
            booksTable.Rows.Add(5, "Евгений Онегин", "Александр Пушкин", 1833, 450.00m);
            booksTable.Rows.Add(6, "Мертвые души", "Николай Гоголь", 1842, 520.00m);
            booksTable.Rows.Add(7, "Тихий Дон", "Михаил Шолохов", 1940, 680.00m);
            booksTable.Rows.Add(8, "Доктор Живаго", "Борис Пастернак", 1957, 590.00m);
            booksTable.Rows.Add(9, "Собачье сердце", "Михаил Булгаков", 1925, 380.00m);
            booksTable.Rows.Add(10, "Идиот", "Федор Достоевский", 1869, 650.00m);

            UpdateRecordCount();
        }

        private void ApplyFilter()
        {
            string filterType = cmbFilterType.SelectedItem.ToString();
            string searchValue = txtSearchValue.Text.Trim();

            if (string.IsNullOrEmpty(searchValue))
            {
                bindingSource.Filter = null;
                return;
            }

            string filterExpression = "";

            switch (filterType)
            {
                case "Автор":
                    filterExpression = $"Author LIKE '%{searchValue}%'";
                    break;
                case "Год":
                    if (int.TryParse(searchValue, out int year))
                    {
                        filterExpression = $"Year = {year}";
                    }
                    break;
                case "Название":
                    filterExpression = $"Title LIKE '%{searchValue}%'";
                    break;
                case "Цена":
                    if (decimal.TryParse(searchValue, out decimal price))
                    {
                        filterExpression = $"Price <= {price}";
                    }
                    break;
            }

            try
            {
                bindingSource.Filter = filterExpression;
                UpdateRecordCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplySorting()
        {
            string sortField = "";
            string sortOrder = radAscending.Checked ? "ASC" : "DESC";

            switch (cmbSortType.SelectedItem.ToString())
            {
                case "Название":
                    sortField = "Title";
                    break;
                case "Цена":
                    sortField = "Price";
                    break;
                case "Автор":
                    sortField = "Author";
                    break;
                case "Год":
                    sortField = "Year";
                    break;
            }

            if (!string.IsNullOrEmpty(sortField))
            {
                bindingSource.Sort = $"{sortField} {sortOrder}";
            }
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"Записей: {bindingSource.Count}";
        }

        private void BindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            UpdateRecordCount();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearchValue.Clear();
            bindingSource.Filter = null;
            UpdateRecordCount();
        }

        private void CmbSortType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplySorting();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Генерируем новый ID
                int newId = booksTable.Rows.Count > 0 ?
                    booksTable.AsEnumerable().Max(row => row.Field<int>("ID")) + 1 : 1;

                // Создаем новую строку
                DataRow newRow = booksTable.NewRow();
                newRow["ID"] = newId;
                newRow["Title"] = "Новая книга";
                newRow["Author"] = "Автор";
                newRow["Year"] = DateTime.Now.Year;
                newRow["Price"] = 0;

                booksTable.Rows.Add(newRow);

                // Перемещаемся к новой записи
                bindingSource.Position = bindingSource.Count - 1;

                // Фокусируемся на поле названия
                txtTitle.Focus();
                txtTitle.SelectAll();

                MessageBox.Show("Новая книга добавлена. Заполните информацию.",
                    "Добавление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current != null)
            {
                DataRowView currentRow = bindingSource.Current as DataRowView;
                string bookTitle = currentRow["Title"].ToString();

                DialogResult result = MessageBox.Show(
                    $"Удалить книгу '{bookTitle}'?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bindingSource.RemoveCurrent();
                    UpdateRecordCount();
                    MessageBox.Show("Книга удалена.", "Удаление",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Завершаем редактирование текущей записи
                bindingSource.EndEdit();

                // Валидация данных
                foreach (DataRow row in booksTable.Rows)
                {
                    if (row.RowState != DataRowState.Deleted)
                    {
                        // Проверка года
                        int year = Convert.ToInt32(row["Year"]);
                        if (year < 1000 || year > DateTime.Now.Year + 5)
                        {
                            MessageBox.Show($"Некорректный год для книги '{row["Title"]}'",
                                "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Проверка цены
                        decimal price = Convert.ToDecimal(row["Price"]);
                        if (price < 0)
                        {
                            MessageBox.Show($"Цена не может быть отрицательной для книги '{row["Title"]}'",
                                "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // Сохраняем в XML
                booksTable.WriteXml("books.xml");

                MessageBox.Show("Данные успешно сохранены в файл 'books.xml'!",
                    "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            bindingSource.CancelEdit();
            booksTable.RejectChanges();
            MessageBox.Show("Изменения отменены.", "Отмена",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}