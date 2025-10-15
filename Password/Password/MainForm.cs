using System;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace PasswordGenerator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            // Настройки размера окна ДО InitializeComponent()
            this.Size = new Size(600, 450);
            this.MinimumSize = new Size(600, 450);
            this.MaximumSize = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            InitializeComponent();
        }

        // Символы для генерации пароля
        private const string lowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string uppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string digitChars = "0123456789";
        private const string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        private void InitializeComponent()
        {
            // Основные настройки формы
            this.Text = "Генератор паролей";
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Заголовок - по центру
            Label titleLabel = new Label();
            titleLabel.Text = "Генератор паролей";
            titleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            titleLabel.Size = new Size(300, 35);
            titleLabel.Location = new Point((this.Width - titleLabel.Width) / 2, 30);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(titleLabel);

            // Поле для длины пароля - по центру
            Label lengthLabel = new Label();
            lengthLabel.Text = "Длина пароля:";
            lengthLabel.Font = new Font("Arial", 14, FontStyle.Regular);
            lengthLabel.Size = new Size(150, 25);
            lengthLabel.Location = new Point((this.Width - 250) / 2, 90);
            this.Controls.Add(lengthLabel);

            NumericUpDown lengthNumeric = new NumericUpDown();
            lengthNumeric.Size = new Size(80, 25);
            lengthNumeric.Location = new Point(lengthLabel.Right + 10, 90);
            lengthNumeric.Minimum = 4;
            lengthNumeric.Maximum = 50;
            lengthNumeric.Value = 12;
            lengthNumeric.Font = new Font("Arial", 12, FontStyle.Regular);
            this.Controls.Add(lengthNumeric);

            // Чекбокс для заглавных букв - по центру
            CheckBox uppercaseCheckBox = new CheckBox();
            uppercaseCheckBox.Text = "Заглавные буквы (A-Z)";
            uppercaseCheckBox.Font = new Font("Arial", 14, FontStyle.Regular);
            uppercaseCheckBox.Size = new Size(280, 25);
            uppercaseCheckBox.Location = new Point((this.Width - uppercaseCheckBox.Width) / 2, 140);
            uppercaseCheckBox.Checked = true;
            this.Controls.Add(uppercaseCheckBox);

            // Чекбокс для цифр - по центру
            CheckBox digitsCheckBox = new CheckBox();
            digitsCheckBox.Text = "Цифры (0-9)";
            digitsCheckBox.Font = new Font("Arial", 14, FontStyle.Regular);
            digitsCheckBox.Size = new Size(200, 25);
            digitsCheckBox.Location = new Point((this.Width - digitsCheckBox.Width) / 2, 180);
            digitsCheckBox.Checked = true;
            this.Controls.Add(digitsCheckBox);

            // Чекбокс для специальных символов - по центру
            CheckBox specialCheckBox = new CheckBox();
            specialCheckBox.Text = "Специальные символы (!@#$)";
            specialCheckBox.Font = new Font("Arial", 14, FontStyle.Regular);
            specialCheckBox.Size = new Size(320, 25);
            specialCheckBox.Location = new Point((this.Width - specialCheckBox.Width) / 2, 220);
            specialCheckBox.Checked = false;
            this.Controls.Add(specialCheckBox);

            // Кнопка генерации - по центру
            Button generateButton = new Button();
            generateButton.Text = "Сгенерировать пароль";
            generateButton.Font = new Font("Arial", 14, FontStyle.Bold);
            generateButton.Size = new Size(250, 40);
            generateButton.Location = new Point((this.Width - generateButton.Width) / 2, 270);
            generateButton.BackColor = Color.LightBlue;
            generateButton.Click += (sender, e) => GeneratePassword(sender, e, lengthNumeric, uppercaseCheckBox, digitsCheckBox, specialCheckBox);
            this.Controls.Add(generateButton);

            // Поле для отображения пароля - по центру
            TextBox passwordTextBox = new TextBox();
            passwordTextBox.Size = new Size(300, 30);
            passwordTextBox.Location = new Point((this.Width - passwordTextBox.Width) / 2, 340);
            passwordTextBox.ReadOnly = true;
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Font = new Font("Arial", 12, FontStyle.Regular);
            passwordTextBox.TextAlign = HorizontalAlignment.Center;
            this.Controls.Add(passwordTextBox);

            // Кнопка копирования - под полем пароля
            Button copyButton = new Button();
            copyButton.Text = "Копировать";
            copyButton.Font = new Font("Arial", 12, FontStyle.Regular);
            copyButton.Size = new Size(100, 30);
            copyButton.Location = new Point((this.Width - copyButton.Width) / 2, 380);
            copyButton.Click += (sender, e) => CopyPassword(passwordTextBox);
            this.Controls.Add(copyButton);
        }

        private void GeneratePassword(object sender, EventArgs e, NumericUpDown lengthControl, CheckBox uppercase, CheckBox digits, CheckBox special)
        {
            int length = (int)lengthControl.Value;
            
            // Создаем строку с доступными символами
            string availableChars = lowercaseChars;
            
            if (uppercase.Checked)
                availableChars += uppercaseChars;
            
            if (digits.Checked)
                availableChars += digitChars;
            
            if (special.Checked)
                availableChars += specialChars;

            // Проверяем, что выбран хотя бы один тип символов
            if (availableChars.Length == 0)
            {
                MessageBox.Show("Выберите хотя бы один тип символов!", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Генерируем пароль
            string password = GenerateRandomString(availableChars, length);
            
            // Находим текстовое поле и устанавливаем пароль
            foreach (Control control in this.Controls)
            {
                if (control.Name == "passwordTextBox")
                {
                    ((TextBox)control).Text = password;
                    break;
                }
            }
        }

        private string GenerateRandomString(string availableChars, int length)
        {
            char[] password = new char[length];
            byte[] randomBytes = new byte[length];
            
            // Используем криптографически безопасный генератор случайных чисел
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(randomBytes);
                
                for (int i = 0; i < length; i++)
                {
                    password[i] = availableChars[randomBytes[i] % availableChars.Length];
                }
            }
            
            return new string(password);
        }

        private void CopyPassword(TextBox passwordTextBox)
        {
            if (!string.IsNullOrEmpty(passwordTextBox.Text))
            {
                Clipboard.SetText(passwordTextBox.Text);
                MessageBox.Show("Успешно скопировано.", "Чётко", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Сначала сгенерируй.", "Ошибочка.", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}