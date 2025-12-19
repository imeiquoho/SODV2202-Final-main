using SODV2202_Final.Data;
using SODV2202_Final.Logic;
using SODV2202_Final.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SODV2202_Final
{
    public partial class Form1 : Form
    {
        private readonly PasswordGenerator _generator = new();
        private readonly PasswordStrengthChecker _checker = new();
        private readonly UserPreferences _prefs = new();
        private readonly ClipboardManager _clipboard = new();

        // FULL DATASETS
        private List<User> _allUsers = new();
        private List<PasswordHistory> _allPasswords = new();

        public Form1()
        {
            InitializeComponent();

            // Hook Form Load event
            this.Load += Form1_Load;
        }

        // ============================================================
        // LOAD USERS INTO TAB 2
        // ============================================================
        private void LoadUsers()
        {
            try
            {
                _allUsers = DatabaseFunctions.GetUsers();
                dataGridUsers.AutoGenerateColumns = true;
                dataGridUsers.DataSource = new BindingList<User>(_allUsers);
            }
            catch (System.Data.SQLite.SQLiteException ex) when (ex.Message.Contains("no such table"))
            {
                _allUsers = new List<User>();
                dataGridUsers.DataSource = new BindingList<User>(_allUsers);
            }
        }


        // ============================================================
        // LOAD PASSWORD HISTORY INTO TAB 3
        // ============================================================
        private void LoadPasswordHistory()
        {
            try
            {
                _allPasswords = DatabaseFunctions.GetPasswordHistory();
                dataGridPasswords.DataSource = _allPasswords.ToList();
            }
            catch (System.Data.SQLite.SQLiteException ex) when (ex.Message.Contains("no such table"))
            {
                _allPasswords = new List<PasswordHistory>();
                dataGridPasswords.DataSource = _allPasswords;
            }
        }


        // ============================================================
        // GENERATE PASSWORD
        // ============================================================
        private async void btnGenerate_Click_1(object sender, EventArgs e)
        {
            _generator.Length = (int)numericUpDownLength.Value; 
            _generator.IncludeUppercase = checkBoxUppercase.Checked;
            _generator.IncludeNumbers = checkBoxNumbers.Checked;
            _generator.IncludeSymbols = checkBoxSymbols.Checked;

            string password = await _generator.GeneratePasswordAsync();
            txtPassword.Text = password;

            int strengthScore = 0;
            if (password.Length >= 8) strengthScore++;
            if (password.Any(char.IsUpper)) strengthScore++;
            if (password.Any(char.IsDigit)) strengthScore++;
            if (password.Any(c => "!@#$%^&*()-_=+[]{}|;:,.<>?".Contains(c))) strengthScore++;

            string strengthText = strengthScore switch
            {
                0 => "Very Weak",
                1 => "Weak",
                2 => "Moderate",
                3 => "Strong",
                4 => "Very Strong",
                _ => "Very Weak"
            };
            lblStrength.Text = strengthText;

            int progressPercent = (int)((strengthScore / 4.0) * 100);
            Color fillColor = strengthScore switch
            {
                0 => Color.Red,
                1 => Color.OrangeRed,
                2 => Color.Orange,
                3 => Color.YellowGreen,
                4 => Color.Green,
                _ => Color.Red
            };

            panelStrengthFill.Width = (panelStrengthBar.Width * progressPercent) / 100;
            if (panelStrengthFill.Width == 0) { panelStrengthFill.Width = 5; }
            panelStrengthFill.BackColor = fillColor;

            // save to UI listbox
            listHistory.Items.Add(password); 
            
            // save to DB
            var record = new PasswordHistory 
            { 
                UserId = 1, 
                PasswordValue = password, 
                Strength = strengthText, Length = 
                password.Length, ContainsUppercase = 
                password.Any(char.IsUpper) ? 1 : 0, 
                ContainsNumbers = password.Any(char.IsDigit) ? 1 : 0, 
                ContainsSymbols = password.Any(c => "!@#$%^&*()-_=+[]{}|;:,.<>?".Contains(c)) ? 1 : 0, 
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }; 
            
            DatabaseFunctions.SavePassword(record); 
            LoadPasswordHistory();
        }

        // ============================================================
        // COPY PASSWORD TO CLIPBOARD
        // ============================================================
        private async void buttonCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                await _clipboard.CopyToClipboardAsync(txtPassword.Text, autoClearSeconds: 10);
                MessageBox.Show("Copied! Clipboard will clear in 10 seconds.");
            }
        }

        // ============================================================
        // THEME SWITCHER
        // ============================================================
        private void comboBoxTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTheme.SelectedItem?.ToString() == "Dark")
            {
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.White;
                this.ForeColor = Color.Black;
            }
        }

        // ============================================================
        // SAVE PREFERENCES
        // ============================================================
        private void buttonSavePrefs_Click(object sender, EventArgs e)
        {
            _prefs.PasswordLength = (int)numericUpDownLength.Value;
            _prefs.IncludeUppercase = checkBoxUppercase.Checked;
            _prefs.IncludeNumbers = checkBoxNumbers.Checked;
            _prefs.IncludeSymbols = checkBoxSymbols.Checked;
            _prefs.Theme = comboBoxTheme.SelectedItem?.ToString() ?? "Light";

            _prefs.Save();
            MessageBox.Show("Preferences saved.");
        }

        // ============================================================
        // LOAD PREFERENCES
        // ============================================================
        private void buttonLoadPrefs_Click(object sender, EventArgs e)
        {
            _prefs.Load();

            numericUpDownLength.Value = _prefs.PasswordLength;
            checkBoxUppercase.Checked = _prefs.IncludeUppercase;
            checkBoxNumbers.Checked = _prefs.IncludeNumbers;
            checkBoxSymbols.Checked = _prefs.IncludeSymbols;
            comboBoxTheme.SelectedItem = _prefs.Theme;

            MessageBox.Show("Preferences loaded.");
        }

        // ============================================================
        // APPLY FILTER
        // ============================================================
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            if (comboFilterField.SelectedIndex < 0 || comboFilterOp.SelectedIndex < 0)
            {
                MessageBox.Show("Select filter field and operator.");
                return;
            }

            string field = comboFilterField.SelectedItem.ToString();
            string op = comboFilterOp.SelectedItem.ToString();
            string value = txtFilterValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show("Enter filter value.");
                return;
            }

            // USER FILTERS
            if (field == "Name" || field == "Email" || field == "Age")
            {
                var filtered = FilterEngine.FilterUsers(_allUsers, field, op, value);
                dataGridUsers.DataSource = filtered;
            }

            // PASSWORD FILTERS
            if (field == "Strength" ||
                field == "Length" ||
                field == "ContainsUppercase" ||
                field == "ContainsNumbers" ||
                field == "ContainsSymbols")
            {
                var filtered = FilterEngine.FilterPasswords(_allPasswords, field, op, value);
                dataGridPasswords.DataSource = filtered;
            }
        }

        // ============================================================
        // RESET FILTER
        // ============================================================
        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            comboFilterField.SelectedIndex = -1;
            comboFilterOp.SelectedIndex = -1;

            dataGridUsers.DataSource = _allUsers;
            dataGridPasswords.DataSource = _allPasswords;
        }

        // ============================================================
        // FORM LOAD — FINAL INITIALIZATION
        // ============================================================
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadPasswordHistory();

            // Load preferences
            _prefs.Load();

            numericUpDownLength.Value = _prefs.PasswordLength;
            checkBoxUppercase.Checked = _prefs.IncludeUppercase;
            checkBoxNumbers.Checked = _prefs.IncludeNumbers;
            checkBoxSymbols.Checked = _prefs.IncludeSymbols;
            comboBoxTheme.SelectedItem = _prefs.Theme;

            // Default filter dropdowns
            comboFilterField.SelectedIndex = 0;
            comboFilterOp.SelectedIndex = 0;
        }

        private void generateSQL_Click(object sender, EventArgs e)
        {
            GenerateSQL d = new GenerateSQL();
            d.Generate();
            LoadUsers();
        }

        private void addUser_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter user's name:", "Add User");
            if (string.IsNullOrWhiteSpace(name)) return;

            string email = Microsoft.VisualBasic.Interaction.InputBox("Enter user's email:", "Add User");
            if (string.IsNullOrWhiteSpace(email)) return;

            string ageInput = Microsoft.VisualBasic.Interaction.InputBox("Enter user's age:", "Add User");
            if (!int.TryParse(ageInput, out int age))
            {
                MessageBox.Show("Invalid age.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User newUser = new User
            {
                Name = name,
                Email = email,
                Age = age,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            try
            {
                DatabaseFunctions.InsertUser(newUser);

                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedUser = dataGridUsers.CurrentRow.DataBoundItem as User;
            if (selectedUser == null)
                return;

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete {selectedUser.Name}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    DatabaseFunctions.DeleteUser(selectedUser.UserId);
                    MessageBox.Show("User removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the grid
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error removing user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void editUser_Click(object sender, EventArgs e)
        {
            if (dataGridUsers.CurrentRow == null)
            {
                MessageBox.Show("Select a user first.");
                return;
            }

            var user = (User)dataGridUsers.CurrentRow.DataBoundItem;

            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter new Name:", "Edit User", user.Name);
            if (string.IsNullOrWhiteSpace(name)) return;

            string email = Microsoft.VisualBasic.Interaction.InputBox("Enter new Email:", "Edit User", user.Email);
            if (string.IsNullOrWhiteSpace(email)) return;

            string ageStr = Microsoft.VisualBasic.Interaction.InputBox("Enter new Age:", "Edit User", user.Age.ToString());
            if (!int.TryParse(ageStr, out int age)) return;

            user.Name = name;
            user.Email = email;
            user.Age = age;

            try
            {
                DatabaseFunctions.UpdateUser(user);
                MessageBox.Show("User updated successfully!");
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message);
            }
        }
    }
}
