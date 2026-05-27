using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ShoeStoreApp
{
    public partial class MainForm : Form
    {
        private TextBox txtSearch;
        private ComboBox cmbSort;
        private ComboBox cmbFilter;
        private Label lblStatus;
        private Label lblCount;
        private Button btnAdd;
        private Button btnDelete;
        private Panel pnlHeader;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel pnlControls;
        private Label label4;
        private Label label3;
        private Label label2;
        private PictureBox pbPhoto;
        private DataGridView dgvProducts;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            lblStatus.Text = $"Пользователь: {UserSession.FullName} | Роль: {UserSession.Role}";

            // Ограничения согласно заданию
            bool canSearchSortFilter = (UserSession.Role == "Администратор" || UserSession.Role == "Менеджер");

            txtSearch.Enabled = cmbSort.Enabled = cmbFilter.Enabled = canSearchSortFilter;

            // Кнопки редактирования только для Админа
            btnAdd.Visible = btnDelete.Visible = (UserSession.Role == "Администратор");

            // Настройка ComboBox
            cmbSort.Items.AddRange(new string[] { "Без сортировки", "Цена (возр.)", "Цена (убыв.)" });
            cmbSort.SelectedIndex = 0;

            cmbFilter.Items.AddRange(new string[] { "Все скидки", "0-10%", "10-15%", "15% и более" });
            cmbFilter.SelectedIndex = 0;
        }

        private void LoadData()
        {
            // Добавили p.ProductPhoto в запрос
            string query = @"SELECT p.ProductArticle as 'Артикул', p.ProductName as 'Наименование', 
                     c.CategoryName as 'Категория', m.ManufacturerName as 'Производитель', 
                     p.ProductCost as 'Цена', p.ProductDiscount as 'Скидка', 
                     p.ProductQuantity as 'Остаток', p.ProductDescription as 'Описание',
                     p.ProductPhoto as 'Фото'
                     FROM Product p 
                     JOIN Category c ON p.CategoryID = c.CategoryID 
                     JOIN Manufacturer m ON p.ManufacturerID = m.ManufacturerID 
                     WHERE 1=1";

            if (txtSearch.Enabled && !string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query += $" AND (p.ProductName LIKE '%{txtSearch.Text}%' OR p.ProductDescription LIKE '%{txtSearch.Text}%')";
            }

            if (cmbFilter.SelectedIndex == 1) query += " AND p.ProductDiscount < 10";
            else if (cmbFilter.SelectedIndex == 2) query += " AND p.ProductDiscount >= 10 AND p.ProductDiscount < 15";
            else if (cmbFilter.SelectedIndex == 3) query += " AND p.ProductDiscount >= 15";

            if (cmbSort.SelectedIndex == 1) query += " ORDER BY p.ProductCost ASC";
            else if (cmbSort.SelectedIndex == 2) query += " ORDER BY p.ProductCost DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgvProducts.DataSource = dt;

            // Скрываем колонку с названием фото, чтобы она не мешалась в таблице
            if (dgvProducts.Columns["Фото"] != null) dgvProducts.Columns["Фото"].Visible = false;

            DataTable countTable = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) FROM Product");
            int total = (int)countTable.Rows[0][0];
            lblCount.Text = $"Выведено: {dt.Rows.Count} из {total}";
        }

        // Подсветка строк со скидкой > 15%
        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProducts.Columns[e.ColumnIndex].HeaderText == "Скидка" && e.Value != null)
            {
                if (Convert.ToInt32(e.Value) >= 15)
                {
                    dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                try
                {
                    // Берем имя файла из колонки "Фото"
                    string photoName = dgvProducts.CurrentRow.Cells["Фото"].Value?.ToString();

                    // Если в базе пусто, используем заглушку
                    if (string.IsNullOrEmpty(photoName)) photoName = "picture.png";

                    // Путь к папке Resources
                    string path = System.IO.Path.Combine(Application.StartupPath, "Resources", photoName);

                    // Если файл существует — показываем, если нет — показываем заглушку
                    if (System.IO.File.Exists(path))
                    {
                        // Очищаем старое изображение из памяти, чтобы не было ошибок доступа
                        if (pbPhoto.Image != null) pbPhoto.Image.Dispose();
                        pbPhoto.Image = Image.FromFile(path);
                    }
                    else
                    {
                        string noPhotoPath = System.IO.Path.Combine(Application.StartupPath, "Resources", "picture.png");
                        if (System.IO.File.Exists(noPhotoPath))
                            pbPhoto.Image = Image.FromFile(noPhotoPath);
                    }
                }
                catch (Exception ex)
                {
                    // На экзамене лучше оставить пустым или вывести в консоль
                    Console.WriteLine(ex.Message);
                }
            }
        }

        // Обработчики событий (привяжи их в дизайнере!)
        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadData();
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => LoadData();
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e) => LoadData();
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e) => Application.Exit();

        private void InitializeComponent()
        {
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pbPhoto = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlControls = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPhoto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(12, 105);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(892, 473);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProducts_CellFormatting);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtSearch.Location = new System.Drawing.Point(57, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 23);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // cmbSort
            // 
            this.cmbSort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbSort.FormattingEnabled = true;
            this.cmbSort.Location = new System.Drawing.Point(360, 8);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.Size = new System.Drawing.Size(121, 23);
            this.cmbSort.TabIndex = 2;
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.cmbSort_SelectedIndexChanged);
            // 
            // cmbFilter
            // 
            this.cmbFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Location = new System.Drawing.Point(618, 9);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(121, 23);
            this.cmbFilter.TabIndex = 3;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(166, 25);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(35, 13);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "label1";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(793, 12);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(35, 13);
            this.lblCount.TabIndex = 5;
            this.lblCount.Text = "label2";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(227)))), ((int)(((byte)(131)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAdd.Location = new System.Drawing.Point(962, 8);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(227)))), ((int)(((byte)(131)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDelete.Location = new System.Drawing.Point(1063, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1166, 59);
            this.pnlHeader.TabIndex = 8;
            // 
            // pbPhoto
            // 
            this.pbPhoto.Location = new System.Drawing.Point(910, 105);
            this.pbPhoto.Name = "pbPhoto";
            this.pbPhoto.Size = new System.Drawing.Size(252, 473);
            this.pbPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPhoto.TabIndex = 10;
            this.pbPhoto.TabStop = false;
            this.pbPhoto.Click += new System.EventHandler(this.pbPhoto_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(104, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "ООО Обувь";
            // 
            // pictureBox1
            // 
            this.pictureBox1.ImageLocation = "C:\\Users\\yrik9\\source\\repos\\ShoeStoreApp\\ShoeStoreApp\\bin\\Debug\\Resources\\icon.PN" +
    "G";
            this.pictureBox1.InitialImage = global::ShoeStoreApp.Properties.Resources.Icon;
            this.pictureBox1.Location = new System.Drawing.Point(12, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(86, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pnlControls
            // 
            this.pnlControls.Controls.Add(this.label4);
            this.pnlControls.Controls.Add(this.label3);
            this.pnlControls.Controls.Add(this.btnDelete);
            this.pnlControls.Controls.Add(this.label2);
            this.pnlControls.Controls.Add(this.btnAdd);
            this.pnlControls.Controls.Add(this.txtSearch);
            this.pnlControls.Controls.Add(this.lblCount);
            this.pnlControls.Controls.Add(this.cmbSort);
            this.pnlControls.Controls.Add(this.cmbFilter);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlControls.Location = new System.Drawing.Point(0, 59);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(1166, 40);
            this.pnlControls.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(487, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Фильтрация по скидке";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(287, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Сортировка";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Поиск";
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1166, 590);
            this.Controls.Add(this.pbPhoto);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.dgvProducts);
            this.Name = "MainForm";
            this.Text = "ООО Обувь";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPhoto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            this.ResumeLayout(false);

        }

        private void pbPhoto_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}