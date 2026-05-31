using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace PersonalFinanceTracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.InitializeDatabase();
                LoadCategoriesFromDatabase();
                SaveData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Initialization error: " + ex.Message);
            }
        }

        private string GetSelectedType()
        {
            string[] possibleNames = { "comboBox1", "cmbType", "cmbTransactionType", "comboBoxType" };

            foreach (string name in possibleNames)
            {
                Control[] found = Controls.Find(name, true);
                if (found.Length > 0 && found[0] is ComboBox cmb)
                {
                    string val = cmb.SelectedItem?.ToString() ?? cmb.Text?.Trim() ?? "";
                    if (!string.IsNullOrWhiteSpace(val))
                        return val;
                }
            }

            foreach (Control ctrl in GetAllControls(this))
            {
                if (ctrl is ComboBox cmb)
                {
                    string val = cmb.SelectedItem?.ToString() ?? cmb.Text?.Trim() ?? "";
                    if (val == "Income" || val == "Expense")
                        return val;
                }
            }

            return "Expense";
        }

        private System.Collections.Generic.IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                yield return ctrl;
                foreach (Control child in GetAllControls(ctrl))
                    yield return child;
            }
        }

        public void SaveData()
        {
            try
            {
                using (SqliteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqliteCommand pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", conn))
                    {
                        pragmaCmd.ExecuteNonQuery();
                    }

                    string sqlTable = @"SELECT t.TransactionID, t.Type, t.Amount, t.Date, t.Description, c.CategoryName 
                                        FROM Transactions t 
                                        LEFT JOIN Categories c ON t.CategoryID = c.CategoryID;";

                    using (SqliteCommand cmd = new SqliteCommand(sqlTable, conn))
                    {
                        using (SqliteDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Columns.Add("ID", typeof(int));
                            dt.Columns.Add("Type", typeof(string));
                            dt.Columns.Add("Amount", typeof(double));
                            dt.Columns.Add("Date", typeof(string));
                            dt.Columns.Add("Description", typeof(string));
                            dt.Columns.Add("Category", typeof(string));

                            while (reader.Read())
                            {
                                dt.Rows.Add(
                                    reader["TransactionID"] != DBNull.Value ? Convert.ToInt32(reader["TransactionID"]) : 0,
                                    reader["Type"]?.ToString() ?? "",
                                    reader["Amount"] != DBNull.Value ? Convert.ToDouble(reader["Amount"]) : 0.0,
                                    reader["Date"]?.ToString() ?? "",
                                    reader["Description"]?.ToString() ?? "",
                                    reader["CategoryName"]?.ToString() ?? "Uncategorized"
                                );
                            }

                            Control[] grids = Controls.Find("dgvTransactions", true);
                            if (grids.Length > 0 && grids[0] is DataGridView grid)
                            {
                                grid.DataSource = null;
                                grid.Columns.Clear();
                                grid.AutoGenerateColumns = true;
                                grid.DataSource = dt;

                                if (grid.Columns.Contains("Description"))
                                    grid.Columns["Description"].Visible = false;
                            }
                        }
                    }

                    string sqlCalc = "SELECT Type, Amount FROM Transactions;";
                    double totalBalance = 0;

                    using (SqliteCommand cmdCalc = new SqliteCommand(sqlCalc, conn))
                    {
                        using (SqliteDataReader reader = cmdCalc.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string type = reader["Type"]?.ToString()?.Trim() ?? "";
                                double amount = Convert.ToDouble(reader["Amount"]);

                                if (type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                                    totalBalance += amount;
                                else
                                    totalBalance -= amount;
                            }
                        }
                    }

                    Control[] labels = Controls.Find("lblTotalBalance", true);
                    if (labels.Length > 0 && labels[0] is Label lbl)
                    {
                        lbl.Text = "Rs. " + totalBalance.ToString("N2");
                        lbl.ForeColor = totalBalance >= 0 ? Color.Green : Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("UI Refresh Skip: " + ex.Message);
            }
        }

        private void LoadCategoriesFromDatabase()
        {
            try
            {
                using (SqliteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT CategoryID, CategoryName FROM Categories;";

                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        using (SqliteDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable dtList = new DataTable();
                            dtList.Columns.Add("CategoryID", typeof(int));
                            dtList.Columns.Add("CategoryName", typeof(string));

                            while (reader.Read())
                            {
                                dtList.Rows.Add(
                                    reader["CategoryID"] != DBNull.Value ? Convert.ToInt32(reader["CategoryID"]) : 0,
                                    reader["CategoryName"]?.ToString() ?? ""
                                );
                            }

                            Control[] lists = Controls.Find("lstCategories", true);
                            if (lists.Length > 0 && lists[0] is ListBox lstCats)
                            {
                                lstCats.DataSource = null;
                                lstCats.DataSource = dtList;
                                lstCats.DisplayMember = "CategoryName";
                                lstCats.ValueMember = "CategoryID";
                            }

                            Control[] combos = Controls.Find("cmbCategory", true);
                            if (combos.Length > 0 && combos[0] is ComboBox cmbCat)
                            {
                                cmbCat.DataSource = null;
                                cmbCat.DataSource = dtList.Copy();
                                cmbCat.DisplayMember = "CategoryName";
                                cmbCat.ValueMember = "CategoryID";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories list: " + ex.Message);
            }
        }

        private int GetSafeCategoryId(SqliteConnection openConn)
        {
            // First try the ComboBox selected value
            Control[] catCtrls = Controls.Find("cmbCategory", true);
            if (catCtrls.Length > 0 && catCtrls[0] is ComboBox cmbCat)
            {
                if (cmbCat.SelectedValue != null &&
                    int.TryParse(cmbCat.SelectedValue.ToString(), out int catId) &&
                    catId > 0)
                {
                    return catId;
                }
            }

            // Fallback: get first real CategoryID from database
            string sqlFirst = "SELECT CategoryID FROM Categories ORDER BY CategoryID LIMIT 1;";
            using (SqliteCommand cmdFirst = new SqliteCommand(sqlFirst, openConn))
            {
                var result = cmdFirst.ExecuteScalar();
                if (result != null)
                    return Convert.ToInt32(result);
            }

            return -1; // No categories exist at all
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            try
            {
                Control[] txts = Controls.Find("txtCategoryName", true);
                if (txts.Length == 0) return;
                TextBox txtCat = (TextBox)txts[0];
                string newCat = txtCat.Text.Trim();

                if (string.IsNullOrWhiteSpace(newCat))
                {
                    MessageBox.Show("Please type a category name first.", "Validation Error");
                    return;
                }

                using (SqliteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT OR IGNORE INTO Categories (CategoryName) VALUES (@categoryName);";
                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@categoryName", newCat);
                        cmd.ExecuteNonQuery();
                    }
                }

                txtCat.Clear();
                LoadCategoriesFromDatabase();
                MessageBox.Show("Category added successfully!", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving category: " + ex.Message);
            }
        }

        private void btnDeleteCategory_Click_1(object sender, EventArgs e)
        {
            try
            {
                Control[] lists = Controls.Find("lstCategories", true);
                if (lists.Length == 0) return;
                ListBox lstCats = (ListBox)lists[0];

                if (lstCats.SelectedValue == null ||
                    !int.TryParse(lstCats.SelectedValue.ToString(), out int categoryId))
                {
                    MessageBox.Show("Please select a category from the list box to delete.", "Selection Required");
                    return;
                }

                if (MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqliteConnection conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM Categories WHERE CategoryID = @id;";
                        using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", categoryId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    LoadCategoriesFromDatabase();
                    MessageBox.Show("Category deleted successfully!", "Deleted");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category: " + ex.Message);
            }
        }

        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                Control[] amountCtrls = Controls.Find("txtAmount", true);
                if (amountCtrls.Length == 0) return;
                TextBox amountBox = (TextBox)amountCtrls[0];

                if (!double.TryParse(amountBox.Text, out double amount) || amount <= 0)
                {
                    MessageBox.Show("Please enter a valid positive numeric amount.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string type = GetSelectedType();

                string date = DateTime.Now.ToString("yyyy-MM-dd");
                Control[] dtp = Controls.Find("dateTimePicker1", true);
                if (dtp.Length > 0 && dtp[0] is DateTimePicker picker)
                    date = picker.Value.ToString("yyyy-MM-dd");

                string desc = "";
                Control[] descCtrls = Controls.Find("textBox2", true);
                if (descCtrls.Length > 0)
                    desc = ((TextBox)descCtrls[0]).Text.Trim();
                else
                {
                    Control[] descCtrls2 = Controls.Find("txtDescription", true);
                    if (descCtrls2.Length > 0)
                        desc = ((TextBox)descCtrls2[0]).Text.Trim();
                }

                using (SqliteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (SqliteCommand pragmaCmd = new SqliteCommand("PRAGMA foreign_keys = ON;", conn))
                    {
                        pragmaCmd.ExecuteNonQuery();
                    }

                    // Get a valid CategoryID safely
                    int categoryId = GetSafeCategoryId(conn);
                    if (categoryId == -1)
                    {
                        MessageBox.Show("No categories found in database. Please add a category first.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = @"INSERT INTO Transactions (Amount, Type, Date, Description, CategoryID) 
                                   VALUES (@amount, @type, @date, @desc, @catId);";

                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@amount", amount);
                        cmd.Parameters.AddWithValue("@type", type);
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@desc", desc);
                        cmd.Parameters.AddWithValue("@catId", categoryId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Transaction ({type}) added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                amountBox.Clear();
                if (Controls.Find("textBox2", true).Length > 0)
                    ((TextBox)Controls.Find("textBox2", true)[0]).Clear();
                if (Controls.Find("txtDescription", true).Length > 0)
                    ((TextBox)Controls.Find("txtDescription", true)[0]).Clear();

                SaveData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving transaction: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                Control[] grids = Controls.Find("dgvTransactions", true);
                if (grids.Length == 0) return;
                DataGridView grid = (DataGridView)grids[0];

                if (grid.CurrentRow == null)
                {
                    MessageBox.Show("Please highlight a row in the data grid table that you want to update.",
                        "Selection Needed");
                    return;
                }

                int selectedTransactionId = Convert.ToInt32(grid.CurrentRow.Cells["ID"].Value);

                Control[] amountCtrls = Controls.Find("txtAmount", true);
                if (amountCtrls.Length == 0) return;
                TextBox amountBox = (TextBox)amountCtrls[0];

                if (!double.TryParse(amountBox.Text, out double newAmount) || newAmount <= 0)
                {
                    MessageBox.Show("Please enter a fresh valid numeric amount to update this item.",
                        "Validation Error");
                    return;
                }

                string newType = GetSelectedType();

                using (SqliteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE Transactions SET Amount = @amount, Type = @type WHERE TransactionID = @id;";
                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@amount", newAmount);
                        cmd.Parameters.AddWithValue("@type", newType);
                        cmd.Parameters.AddWithValue("@id", selectedTransactionId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Transaction updated successfully!", "Updated");
                SaveData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating transaction entry: " + ex.Message, "Error");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                    "Are you sure you want to completely clear ALL transactions and category tables from the database? This cannot be undone.",
                    "Factory Reset Application",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    using (SqliteConnection conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        using (SqliteCommand cmd = new SqliteCommand(
                            "DELETE FROM Transactions; DELETE FROM Categories WHERE CategoryID > 1;", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (Controls.Find("txtAmount", true).Length > 0)
                        ((TextBox)Controls.Find("txtAmount", true)[0]).Clear();
                    if (Controls.Find("textBox2", true).Length > 0)
                        ((TextBox)Controls.Find("textBox2", true)[0]).Clear();
                    if (Controls.Find("txtDescription", true).Length > 0)
                        ((TextBox)Controls.Find("txtDescription", true)[0]).Clear();
                    if (Controls.Find("txtCategoryName", true).Length > 0)
                        ((TextBox)Controls.Find("txtCategoryName", true)[0]).Clear();

                    LoadCategoriesFromDatabase();
                    SaveData();
                    MessageBox.Show("Application logs completely wiped clean!", "Reset Complete");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error performing application factory wipe: " + ex.Message);
            }
        }

        private void btnDeleteTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                Control[] grids = Controls.Find("dgvTransactions", true);
                if (grids.Length == 0) return;
                DataGridView grid = (DataGridView)grids[0];

                if (grid.CurrentRow == null)
                {
                    MessageBox.Show("Please select a transaction row from the table list to delete.",
                        "Selection Required");
                    return;
                }

                int transactionId = Convert.ToInt32(grid.CurrentRow.Cells["ID"].Value);

                if (MessageBox.Show("Are you sure you want to delete this transaction permanently?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqliteConnection conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM Transactions WHERE TransactionID = @id;";
                        using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", transactionId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Transaction deleted successfully!", "Deleted");
                    SaveData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting transaction: " + ex.Message, "Error");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void panel2_Paint_1(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}