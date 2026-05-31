namespace PersonalFinanceTracker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            label1 = new Label();
            lblTotalBalance = new Label();
            label4 = new Label();
            txtAmount = new TextBox();
            cmbTransactionType = new ComboBox();
            label3 = new Label();
            cmbCategory = new ComboBox();
            btnClear = new Button();
            btnAddTransaction = new Button();
            panelSettings = new Panel();
            label2 = new Label();
            btnUpdateTransaction = new Button();
            btnDeleteTransaction = new Button();
            dgvTransactions = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            panel3 = new Panel();
            btnAddCategory = new Button();
            btnDeleteCategory = new Button();
            txtCategoryName = new TextBox();
            lstCategories = new ListBox();
            label5 = new Label();
            panel1 = new Panel();
            button2 = new Button();
            button3 = new Button();
            button1 = new Button();
            button4 = new Button();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.AliceBlue;
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(label4);
            flowLayoutPanel1.Controls.Add(txtAmount);
            flowLayoutPanel1.Controls.Add(cmbTransactionType);
            flowLayoutPanel1.Controls.Add(label3);
            flowLayoutPanel1.Controls.Add(cmbCategory);
            flowLayoutPanel1.Controls.Add(btnClear);
            flowLayoutPanel1.Controls.Add(btnAddTransaction);
            flowLayoutPanel1.Controls.Add(panelSettings);
            flowLayoutPanel1.Controls.Add(btnUpdateTransaction);
            flowLayoutPanel1.Controls.Add(btnDeleteTransaction);
            flowLayoutPanel1.Controls.Add(dgvTransactions);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.Location = new Point(202, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(641, 487);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.AliceBlue;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblTotalBalance);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(156, 43);
            panel2.TabIndex = 11;
            panel2.Paint += panel2_Paint_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(2, 0);
            label1.Name = "label1";
            label1.Size = new Size(80, 15);
            label1.TabIndex = 0;
            label1.Text = "Total Balance";
            label1.Click += label1_Click;
            // 
            // lblTotalBalance
            // 
            lblTotalBalance.AutoSize = true;
            lblTotalBalance.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalBalance.Location = new Point(3, 11);
            lblTotalBalance.Name = "lblTotalBalance";
            lblTotalBalance.Size = new Size(62, 30);
            lblTotalBalance.TabIndex = 1;
            lblTotalBalance.Text = "$0.00";
            lblTotalBalance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(165, 0);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 4;
            label4.Text = "Amount:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(225, 3);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 23);
            txtAmount.TabIndex = 5;
            // 
            // cmbTransactionType
            // 
            cmbTransactionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTransactionType.FormattingEnabled = true;
            cmbTransactionType.Items.AddRange(new object[] { "Income", "Expense" });
            cmbTransactionType.Location = new Point(331, 3);
            cmbTransactionType.Name = "cmbTransactionType";
            cmbTransactionType.Size = new Size(87, 23);
            cmbTransactionType.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(424, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 2;
            label3.Text = "Category:";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Food", "Rent", "Bill", "Fun" });
            cmbCategory.Location = new Point(488, 3);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 3;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Red;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(3, 52);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear All";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnAddTransaction
            // 
            btnAddTransaction.BackColor = Color.MediumSeaGreen;
            btnAddTransaction.FlatStyle = FlatStyle.Flat;
            btnAddTransaction.ForeColor = Color.White;
            btnAddTransaction.Location = new Point(84, 52);
            btnAddTransaction.Name = "btnAddTransaction";
            btnAddTransaction.Size = new Size(75, 23);
            btnAddTransaction.TabIndex = 6;
            btnAddTransaction.Text = "Add Transaction\r\n\r\n\r\n";
            btnAddTransaction.UseVisualStyleBackColor = false;
            btnAddTransaction.Click += btnAddTransaction_Click;
            // 
            // panelSettings
            // 
            panelSettings.Controls.Add(label2);
            panelSettings.Location = new Point(165, 52);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new Size(141, 66);
            panelSettings.TabIndex = 11;
            panelSettings.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 23);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 0;
            label2.Text = "System Settings";
            // 
            // btnUpdateTransaction
            // 
            btnUpdateTransaction.BackColor = Color.SteelBlue;
            btnUpdateTransaction.FlatStyle = FlatStyle.Flat;
            btnUpdateTransaction.ForeColor = SystemColors.ButtonHighlight;
            btnUpdateTransaction.Location = new Point(312, 52);
            btnUpdateTransaction.Name = "btnUpdateTransaction";
            btnUpdateTransaction.Size = new Size(75, 23);
            btnUpdateTransaction.TabIndex = 14;
            btnUpdateTransaction.Text = "Update Selected";
            btnUpdateTransaction.UseVisualStyleBackColor = false;
            btnUpdateTransaction.Click += btnUpdateTransaction_Click;
            // 
            // btnDeleteTransaction
            // 
            btnDeleteTransaction.BackColor = Color.Crimson;
            btnDeleteTransaction.FlatStyle = FlatStyle.Flat;
            btnDeleteTransaction.ForeColor = SystemColors.ButtonHighlight;
            btnDeleteTransaction.Location = new Point(393, 52);
            btnDeleteTransaction.Name = "btnDeleteTransaction";
            btnDeleteTransaction.Size = new Size(75, 23);
            btnDeleteTransaction.TabIndex = 13;
            btnDeleteTransaction.Text = "Delete Selected";
            btnDeleteTransaction.UseVisualStyleBackColor = false;
            btnDeleteTransaction.Click += btnDeleteTransaction_Click;
            // 
            // dgvTransactions
            // 
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvTransactions.BackgroundColor = Color.White;
            dgvTransactions.BorderStyle = BorderStyle.None;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Columns.AddRange(new DataGridViewColumn[] { colDate, colType, colCategory, colAmount });
            dgvTransactions.Location = new Point(3, 124);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.Size = new Size(446, 273);
            dgvTransactions.TabIndex = 9;
            // 
            // colDate
            // 
            colDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDate.FillWeight = 52.33041F;
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 100;
            colDate.Name = "colDate";
            // 
            // colType
            // 
            colType.HeaderText = " Type";
            colType.Name = "colType";
            colType.Width = 59;
            // 
            // colCategory
            // 
            colCategory.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colCategory.FillWeight = 150F;
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 150;
            colCategory.Name = "colCategory";
            colCategory.Width = 150;
            // 
            // colAmount
            // 
            colAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colAmount.FillWeight = 98.47716F;
            colAmount.HeaderText = "Amount";
            colAmount.MinimumWidth = 100;
            colAmount.Name = "colAmount";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnAddCategory);
            panel3.Controls.Add(btnDeleteCategory);
            panel3.Controls.Add(txtCategoryName);
            panel3.Controls.Add(lstCategories);
            panel3.Controls.Add(label5);
            panel3.ImeMode = ImeMode.NoControl;
            panel3.Location = new Point(455, 124);
            panel3.Name = "panel3";
            panel3.Size = new Size(170, 239);
            panel3.TabIndex = 15;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Location = new Point(3, 213);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(75, 23);
            btnAddCategory.TabIndex = 4;
            btnAddCategory.Text = "Add Category";
            btnAddCategory.UseVisualStyleBackColor = true;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // btnDeleteCategory
            // 
            btnDeleteCategory.Location = new Point(92, 213);
            btnDeleteCategory.Name = "btnDeleteCategory";
            btnDeleteCategory.Size = new Size(75, 23);
            btnDeleteCategory.TabIndex = 3;
            btnDeleteCategory.Text = "Delete Category";
            btnDeleteCategory.UseVisualStyleBackColor = true;
            btnDeleteCategory.Click += btnDeleteCategory_Click_1;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(39, 170);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(100, 23);
            txtCategoryName.TabIndex = 2;
            // 
            // lstCategories
            // 
            lstCategories.FormattingEnabled = true;
            lstCategories.ItemHeight = 15;
            lstCategories.Location = new Point(0, 38);
            lstCategories.Name = "lstCategories";
            lstCategories.Size = new Size(167, 199);
            lstCategories.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(26, 9);
            label5.Name = "label5";
            label5.Size = new Size(113, 15);
            label5.TabIndex = 0;
            label5.Text = "Manage Categories";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button4);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(202, 487);
            panel1.TabIndex = 10;
            panel1.Paint += panel1_Paint;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Top;
            button2.FlatAppearance.BorderColor = Color.Black;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(0, 69);
            button2.Name = "button2";
            button2.Size = new Size(202, 26);
            button2.TabIndex = 2;
            button2.Text = "Expense";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.FlatAppearance.BorderColor = Color.Black;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(0, 46);
            button3.Name = "button3";
            button3.Size = new Size(202, 23);
            button3.TabIndex = 3;
            button3.Text = "Transaction History";
            button3.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Top;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(0, 23);
            button1.Name = "button1";
            button1.Size = new Size(202, 23);
            button1.TabIndex = 1;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Top;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.White;
            button4.Location = new Point(0, 0);
            button4.Name = "button4";
            button4.Size = new Size(202, 23);
            button4.TabIndex = 4;
            button4.Text = "Settings";
            button4.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(839, 487);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Form1";
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel1;
        private Label label3;
        private ComboBox cmbCategory;
        private Label label4;
        private TextBox txtAmount;
        private Button btnAddTransaction;
        private Button btnClear;
        private DataGridView dgvTransactions;
        private Panel panel1;
        private Button button4;
        private Button button3;
        private Button button1;
        private Button button2;
        private Panel panel2;
        private Label lblTotalBalance;
        private Label label1;
        private Panel panelSettings;
        private Label label2;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colAmount;
        private ComboBox cmbTransactionType;
        private Button btnDeleteTransaction;
        private Button btnUpdateTransaction;
        private Panel panel3;
        private Label label5;
        private TextBox txtCategoryName;
        private ListBox lstCategories;
        private Button btnAddCategory;
        private Button btnDeleteCategory;
    }
}
