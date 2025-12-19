using System.Drawing;
using System.Windows.Forms;

namespace SODV2202_Final
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabPagePassword = new TabPage();
            panelStrengthBar = new Panel();
            panelStrengthFill = new Panel();
            generateSQL = new Button();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnGenerate = new Button();
            numericUpDownLength = new NumericUpDown();
            checkBoxUppercase = new CheckBox();
            checkBoxNumbers = new CheckBox();
            checkBoxSymbols = new CheckBox();
            lblStrength = new Label();
            buttonCopy = new Button();
            comboBoxTheme = new ComboBox();
            numericUpDownTimeout = new NumericUpDown();
            buttonSavePrefs = new Button();
            buttonLoadPrefs = new Button();
            listHistory = new ListBox();
            tabPageUsers = new TabPage();
            editUser = new Button();
            deleteUser = new Button();
            addUser = new Button();
            dataGridUsers = new DataGridView();
            tabPageHistory = new TabPage();
            dataGridPasswords = new DataGridView();
            tabPageFilters = new TabPage();
            lblFilterField = new Label();
            comboFilterField = new ComboBox();
            lblFilterOp = new Label();
            comboFilterOp = new ComboBox();
            lblFilterValue = new Label();
            txtFilterValue = new TextBox();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            tabControlMain.SuspendLayout();
            tabPagePassword.SuspendLayout();
            panelStrengthBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLength).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTimeout).BeginInit();
            tabPageUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridUsers).BeginInit();
            tabPageHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridPasswords).BeginInit();
            tabPageFilters.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPagePassword);
            tabControlMain.Controls.Add(tabPageUsers);
            tabControlMain.Controls.Add(tabPageHistory);
            tabControlMain.Controls.Add(tabPageFilters);
            tabControlMain.Location = new Point(10, 10);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(880, 580);
            tabControlMain.TabIndex = 0;
            // 
            // tabPagePassword
            // 
            tabPagePassword.Controls.Add(panelStrengthBar);
            tabPagePassword.Controls.Add(generateSQL);
            tabPagePassword.Controls.Add(lblPassword);
            tabPagePassword.Controls.Add(txtPassword);
            tabPagePassword.Controls.Add(btnGenerate);
            tabPagePassword.Controls.Add(numericUpDownLength);
            tabPagePassword.Controls.Add(checkBoxUppercase);
            tabPagePassword.Controls.Add(checkBoxNumbers);
            tabPagePassword.Controls.Add(checkBoxSymbols);
            tabPagePassword.Controls.Add(lblStrength);
            tabPagePassword.Controls.Add(buttonCopy);
            tabPagePassword.Controls.Add(comboBoxTheme);
            tabPagePassword.Controls.Add(numericUpDownTimeout);
            tabPagePassword.Controls.Add(buttonSavePrefs);
            tabPagePassword.Controls.Add(buttonLoadPrefs);
            tabPagePassword.Controls.Add(listHistory);
            tabPagePassword.Location = new Point(4, 29);
            tabPagePassword.Name = "tabPagePassword";
            tabPagePassword.Size = new Size(872, 547);
            tabPagePassword.TabIndex = 0;
            tabPagePassword.Text = "Password Generator";
            // 
            // panelStrengthBar
            // 
            panelStrengthBar.BorderStyle = BorderStyle.FixedSingle;
            panelStrengthBar.Controls.Add(panelStrengthFill);
            panelStrengthBar.Location = new Point(20, 263);
            panelStrengthBar.Name = "panelStrengthBar";
            panelStrengthBar.Size = new Size(350, 36);
            panelStrengthBar.TabIndex = 16;
            // 
            // panelStrengthFill
            // 
            panelStrengthFill.BackColor = Color.Green;
            panelStrengthFill.Dock = DockStyle.Left;
            panelStrengthFill.Location = new Point(0, 0);
            panelStrengthFill.Name = "panelStrengthFill";
            panelStrengthFill.Size = new Size(0, 34);
            panelStrengthFill.TabIndex = 0;
            // 
            // generateSQL
            // 
            generateSQL.Location = new Point(20, 501);
            generateSQL.Name = "generateSQL";
            generateSQL.Size = new Size(150, 30);
            generateSQL.TabIndex = 15;
            generateSQL.Text = "Generate SQL";
            generateSQL.TextAlign = ContentAlignment.BottomCenter;
            generateSQL.Click += generateSQL_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 20);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(143, 20);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Generated Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(20, 50);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(350, 27);
            txtPassword.TabIndex = 1;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(20, 90);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(120, 30);
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "Generate";
            btnGenerate.Click += btnGenerate_Click_1;
            // 
            // numericUpDownLength
            // 
            numericUpDownLength.Location = new Point(160, 92);
            numericUpDownLength.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numericUpDownLength.Name = "numericUpDownLength";
            numericUpDownLength.Size = new Size(100, 27);
            numericUpDownLength.TabIndex = 3;
            // 
            // checkBoxUppercase
            // 
            checkBoxUppercase.Location = new Point(20, 140);
            checkBoxUppercase.Name = "checkBoxUppercase";
            checkBoxUppercase.Size = new Size(104, 24);
            checkBoxUppercase.TabIndex = 4;
            checkBoxUppercase.Text = "Uppercase";
            // 
            // checkBoxNumbers
            // 
            checkBoxNumbers.Location = new Point(20, 170);
            checkBoxNumbers.Name = "checkBoxNumbers";
            checkBoxNumbers.Size = new Size(104, 24);
            checkBoxNumbers.TabIndex = 5;
            checkBoxNumbers.Text = "Numbers";
            // 
            // checkBoxSymbols
            // 
            checkBoxSymbols.Location = new Point(20, 200);
            checkBoxSymbols.Name = "checkBoxSymbols";
            checkBoxSymbols.Size = new Size(104, 24);
            checkBoxSymbols.TabIndex = 6;
            checkBoxSymbols.Text = "Symbols";
            // 
            // lblStrength
            // 
            lblStrength.AutoSize = true;
            lblStrength.Location = new Point(20, 240);
            lblStrength.Name = "lblStrength";
            lblStrength.Size = new Size(68, 20);
            lblStrength.TabIndex = 7;
            lblStrength.Text = "Strength:";
            // 
            // buttonCopy
            // 
            buttonCopy.Location = new Point(20, 305);
            buttonCopy.Name = "buttonCopy";
            buttonCopy.Size = new Size(100, 30);
            buttonCopy.TabIndex = 9;
            buttonCopy.Text = "Copy";
            buttonCopy.Click += buttonCopy_Click;
            // 
            // comboBoxTheme
            // 
            comboBoxTheme.Items.AddRange(new object[] { "Light", "Dark" });
            comboBoxTheme.Location = new Point(20, 345);
            comboBoxTheme.Name = "comboBoxTheme";
            comboBoxTheme.Size = new Size(150, 28);
            comboBoxTheme.TabIndex = 10;
            comboBoxTheme.SelectedIndexChanged += comboBoxTheme_SelectedIndexChanged;
            // 
            // numericUpDownTimeout
            // 
            numericUpDownTimeout.Location = new Point(20, 385);
            numericUpDownTimeout.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numericUpDownTimeout.Name = "numericUpDownTimeout";
            numericUpDownTimeout.Size = new Size(100, 27);
            numericUpDownTimeout.TabIndex = 11;
            // 
            // buttonSavePrefs
            // 
            buttonSavePrefs.Location = new Point(20, 425);
            buttonSavePrefs.Name = "buttonSavePrefs";
            buttonSavePrefs.Size = new Size(150, 30);
            buttonSavePrefs.TabIndex = 12;
            buttonSavePrefs.Text = "Save Preferences";
            buttonSavePrefs.Click += buttonSavePrefs_Click;
            // 
            // buttonLoadPrefs
            // 
            buttonLoadPrefs.Location = new Point(20, 465);
            buttonLoadPrefs.Name = "buttonLoadPrefs";
            buttonLoadPrefs.Size = new Size(150, 30);
            buttonLoadPrefs.TabIndex = 13;
            buttonLoadPrefs.Text = "Load Preferences";
            buttonLoadPrefs.Click += buttonLoadPrefs_Click;
            // 
            // listHistory
            // 
            listHistory.Location = new Point(420, 50);
            listHistory.Name = "listHistory";
            listHistory.Size = new Size(430, 424);
            listHistory.TabIndex = 14;
            // 
            // tabPageUsers
            // 
            tabPageUsers.Controls.Add(editUser);
            tabPageUsers.Controls.Add(deleteUser);
            tabPageUsers.Controls.Add(addUser);
            tabPageUsers.Controls.Add(dataGridUsers);
            tabPageUsers.Location = new Point(4, 29);
            tabPageUsers.Name = "tabPageUsers";
            tabPageUsers.Size = new Size(872, 547);
            tabPageUsers.TabIndex = 1;
            tabPageUsers.Text = "Users";
            // 
            // editUser
            // 
            editUser.Location = new Point(726, 80);
            editUser.Name = "editUser";
            editUser.Size = new Size(133, 29);
            editUser.TabIndex = 3;
            editUser.Text = "Edit User";
            editUser.UseVisualStyleBackColor = true;
            editUser.Click += editUser_Click;
            // 
            // deleteUser
            // 
            deleteUser.Location = new Point(726, 45);
            deleteUser.Name = "deleteUser";
            deleteUser.Size = new Size(133, 29);
            deleteUser.TabIndex = 2;
            deleteUser.Text = "Delete User";
            deleteUser.UseVisualStyleBackColor = true;
            deleteUser.Click += deleteUser_Click;
            // 
            // addUser
            // 
            addUser.Location = new Point(726, 10);
            addUser.Name = "addUser";
            addUser.Size = new Size(133, 29);
            addUser.TabIndex = 1;
            addUser.Text = "Add User";
            addUser.UseVisualStyleBackColor = true;
            addUser.Click += addUser_Click;
            // 
            // dataGridUsers
            // 
            dataGridUsers.AllowUserToAddRows = false;
            dataGridUsers.AllowUserToDeleteRows = false;
            dataGridUsers.ColumnHeadersHeight = 29;
            dataGridUsers.Location = new Point(10, 10);
            dataGridUsers.Name = "dataGridUsers";
            dataGridUsers.ReadOnly = true;
            dataGridUsers.RowHeadersWidth = 51;
            dataGridUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridUsers.Size = new Size(710, 520);
            dataGridUsers.TabIndex = 0;
            // 
            // tabPageHistory
            // 
            tabPageHistory.Controls.Add(dataGridPasswords);
            tabPageHistory.Location = new Point(4, 29);
            tabPageHistory.Name = "tabPageHistory";
            tabPageHistory.Size = new Size(872, 547);
            tabPageHistory.TabIndex = 2;
            tabPageHistory.Text = "Password History";
            // 
            // dataGridPasswords
            // 
            dataGridPasswords.AllowUserToAddRows = false;
            dataGridPasswords.AllowUserToDeleteRows = false;
            dataGridPasswords.ColumnHeadersHeight = 29;
            dataGridPasswords.Location = new Point(10, 10);
            dataGridPasswords.Name = "dataGridPasswords";
            dataGridPasswords.ReadOnly = true;
            dataGridPasswords.RowHeadersWidth = 51;
            dataGridPasswords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridPasswords.Size = new Size(840, 520);
            dataGridPasswords.TabIndex = 0;
            // 
            // tabPageFilters
            // 
            tabPageFilters.Controls.Add(lblFilterField);
            tabPageFilters.Controls.Add(comboFilterField);
            tabPageFilters.Controls.Add(lblFilterOp);
            tabPageFilters.Controls.Add(comboFilterOp);
            tabPageFilters.Controls.Add(lblFilterValue);
            tabPageFilters.Controls.Add(txtFilterValue);
            tabPageFilters.Controls.Add(btnApplyFilter);
            tabPageFilters.Controls.Add(btnResetFilter);
            tabPageFilters.Location = new Point(4, 29);
            tabPageFilters.Name = "tabPageFilters";
            tabPageFilters.Size = new Size(872, 547);
            tabPageFilters.TabIndex = 3;
            tabPageFilters.Text = "Filters";
            // 
            // lblFilterField
            // 
            lblFilterField.AutoSize = true;
            lblFilterField.Location = new Point(20, 20);
            lblFilterField.Name = "lblFilterField";
            lblFilterField.Size = new Size(44, 20);
            lblFilterField.TabIndex = 0;
            lblFilterField.Text = "Field:";
            // 
            // comboFilterField
            // 
            comboFilterField.Items.AddRange(new object[] { "Name", "Email", "Age", "Strength", "Length", "ContainsUppercase", "ContainsNumbers", "ContainsSymbols" });
            comboFilterField.Location = new Point(20, 50);
            comboFilterField.Name = "comboFilterField";
            comboFilterField.Size = new Size(200, 28);
            comboFilterField.TabIndex = 1;
            // 
            // lblFilterOp
            // 
            lblFilterOp.AutoSize = true;
            lblFilterOp.Location = new Point(250, 20);
            lblFilterOp.Name = "lblFilterOp";
            lblFilterOp.Size = new Size(72, 20);
            lblFilterOp.TabIndex = 2;
            lblFilterOp.Text = "Operator:";
            // 
            // comboFilterOp
            // 
            comboFilterOp.Items.AddRange(new object[] { "=", ">", "<", "Contains" });
            comboFilterOp.Location = new Point(250, 50);
            comboFilterOp.Name = "comboFilterOp";
            comboFilterOp.Size = new Size(150, 28);
            comboFilterOp.TabIndex = 3;
            // 
            // lblFilterValue
            // 
            lblFilterValue.AutoSize = true;
            lblFilterValue.Location = new Point(420, 20);
            lblFilterValue.Name = "lblFilterValue";
            lblFilterValue.Size = new Size(48, 20);
            lblFilterValue.TabIndex = 4;
            lblFilterValue.Text = "Value:";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(420, 50);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(200, 27);
            txtFilterValue.TabIndex = 5;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(20, 100);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(150, 30);
            btnApplyFilter.TabIndex = 6;
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(200, 100);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(150, 30);
            btnResetFilter.TabIndex = 7;
            btnResetFilter.Text = "Reset Filter";
            btnResetFilter.Click += btnResetFilter_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(tabControlMain);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Generator Tool";
            tabControlMain.ResumeLayout(false);
            tabPagePassword.ResumeLayout(false);
            tabPagePassword.PerformLayout();
            panelStrengthBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDownLength).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTimeout).EndInit();
            tabPageUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridUsers).EndInit();
            tabPageHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridPasswords).EndInit();
            tabPageFilters.ResumeLayout(false);
            tabPageFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlMain;
        private TabPage tabPagePassword;
        private TabPage tabPageUsers;
        private TabPage tabPageHistory;
        private TabPage tabPageFilters;

        // TAB 1 Controls
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnGenerate;
        private NumericUpDown numericUpDownLength;
        private CheckBox checkBoxUppercase;
        private CheckBox checkBoxNumbers;
        private CheckBox checkBoxSymbols;
        private Label lblStrength;
        private Button buttonCopy;
        private ListBox listHistory;
        private ComboBox comboBoxTheme;
        private NumericUpDown numericUpDownTimeout;
        private Button buttonSavePrefs;
        private Button buttonLoadPrefs;

        // TAB 2 + TAB 3
        private DataGridView dataGridUsers;
        private DataGridView dataGridPasswords;

        // TAB 4 Filters
        private Label lblFilterField;
        private ComboBox comboFilterField;
        private Label lblFilterOp;
        private ComboBox comboFilterOp;
        private Label lblFilterValue;
        private TextBox txtFilterValue;
        private Button btnApplyFilter;
        private Button btnResetFilter;
        private Button generateSQL;
        private Button addUser;
        private Button deleteUser;
        private Button editUser;
        private Panel panelStrengthBar;
        private Panel panelStrengthFill;
    }
}
