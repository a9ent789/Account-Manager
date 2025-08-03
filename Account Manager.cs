//Tecumseh McMullin
//OOP pject

//Declaring libraries
using Account_holders.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//Declaring namespace
namespace Account_holders
{
    //Main class for the form
    public partial class Form1 : Form
    {
        //Declaring a list to hold account objects
        List<Account> accountL = new List<Account>();
        //Constructor for the Form1 class
        public Form1()
        {
            //Load the user control from the Login Forms.dll assembly
            var ObjectIntro = new Login_Forms.UserControl1();
            // Set the size of the user control
            Assembly assembly = Assembly.LoadFrom("Login Forms.dll");
            // Get the type of the UserControl from the assembly
            Type controlType = assembly.GetType("Login_Forms.UserControl1");

            //If the control type is found and it is a UserControl, create an instance and add it to the form
            if (controlType != null && typeof(UserControl).IsAssignableFrom(controlType))
            {
                //Create an instance of the UserControl and set its properties
                UserControl controlInstance = (UserControl)Activator.CreateInstance(controlType);
                controlInstance.Dock = DockStyle.Fill;
                this.Controls.Add(controlInstance);
            }
            //Initialize the form and set its start position
            Form form = new Form();

            InitializeComponent();
            Account account = new premiumAccount("Tecumseh", "McMullin", "tecmcmul@uat.edu", "password123", "a9ent789", true);
            accountL.Add(account);
            dataGridView1.DataSource = accountL;
        }

        // Event handler for when the form loads
        private void label2_Click(object sender, EventArgs e)
        {

        }
        // Event handler for when the form loads
        private void Form1_Load(object sender, EventArgs e)
        {
            // Set the start position of the form to the center of the screen
            this.StartPosition = FormStartPosition.CenterScreen;
            // Set the size of the form
            this.Size = new Size(800, 600);
            // Set the title of the form
            this.Text = "Account Manager";
        }
        // Event handlers for text changed events
        private void FName_TextChanged(object sender, EventArgs e)
        {

        }
        // Event handlers for text changed events
        private void LName_TextChanged(object sender, EventArgs e)
        {

        }
        // Event handlers for text changed events
        private void EmailAdd_TextChanged(object sender, EventArgs e)
        {

        }
        // Event handlers for text changed events
        private void UsernameAdd_TextChanged(object sender, EventArgs e)
        {

        }
        // Event handlers for text changed events
        private void PasswordAdd_TextChanged(object sender, EventArgs e)
        {

        }
        // Event handler for the Sign Up button click event
        private void SignUpB_Click(object sender, EventArgs e)
        {
            // Check if the premium account checkbox is checked
            if (checkBox1.Checked)
            {
                // If it is checked, create a new premium account and add it to the list
                premiumAccount newPremiumAccount = new premiumAccount(
                    FName.Text,
                    LName.Text,
                    EmailAdd.Text,
                    PasswordAdd.Text,
                    UsernameAdd.Text,
                    true
                );
                // Set the premium account's IsPremium property to true
                accountL.Add(newPremiumAccount);
                // Clear the input fields
                FName.Clear();
                LName.Clear();
                EmailAdd.Clear();
                PasswordAdd.Clear();
                UsernameAdd.Clear();
                checkBox1.Checked = false;
                // Refresh the data grid view to show the new account
                gridRefresh();
            }
            // If the premium account checkbox is not checked, create a regular account
            else
            {

                // Check if any of the input fields are empty
                if (string.IsNullOrWhiteSpace(FName.Text) || string.IsNullOrWhiteSpace(LName.Text) ||
                    string.IsNullOrWhiteSpace(EmailAdd.Text) || string.IsNullOrWhiteSpace(PasswordAdd.Text) ||
                    string.IsNullOrWhiteSpace(UsernameAdd.Text))
                {
                    // Show a message box if any field is empty
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }
                // If all fields are filled, create a new regular account and add it to the list
                Account newAccount = new Account(
                    FName.Text,
                    LName.Text,
                    EmailAdd.Text,
                    PasswordAdd.Text,
                    UsernameAdd.Text
                );

                //adding the account to the list
                accountL.Add(newAccount);

                // Clear the input fields after adding the account
                FName.Clear();
                LName.Clear();
                EmailAdd.Clear();
                PasswordAdd.Clear();
                UsernameAdd.Clear();
                gridRefresh();

            }

        }

        // Event handler for the Remove Account button click event
        private void RemoveAc_Click(object sender, EventArgs e)
        {
            // Check if any row is selected in the data grid view
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected row and retrieve the account object from it
                var selectedRow = dataGridView1.SelectedRows[0];
                // Cast the DataBoundItem to Account type
                var accountToRemove = (Account)selectedRow.DataBoundItem;
                // Prompt the user to confirm the removal of the account
                string userAcc = Prompt.ShowDialog("Please enter account username to remove account", "Remove Account");
                // Check if the user entered a username
                if (!string.IsNullOrWhiteSpace(userAcc))
                {
                    // If the entered username matches the account's username, remove the account from the list
                    if (userAcc == accountToRemove.Username)
                    {
                        // Show a message box confirming the removal
                        accountL.Remove(accountToRemove);
                        gridRefresh();
                    }
                }
            }
            // If no row is selected, show a message box
            else
            {
                MessageBox.Show("Please select an account to remove.");
            }
        }

        // Event handler for the Reset Password button click event
        private void ResetPass_Click(object sender, EventArgs e)
        {
            // Check if any row is selected in the data grid view
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected row and retrieve the account object from it
                var selectedRow = dataGridView1.SelectedRows[0];
                // Cast the DataBoundItem to Account type
                var accountToReset = (Account)selectedRow.DataBoundItem;
                // Prompt the user to enter a new password
                string newPassword = Prompt.ShowDialog("Enter new password:", "Reset Password");
                // Check if the user entered a new password
                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    // If a new password is entered, update the account's password
                    accountToReset.Password = newPassword;
                    gridRefresh();
                }
            }
            // If no row is selected, show a message box
            else
            {
                MessageBox.Show("Please select an account to reset the password.");
            }
        }

        // Event handler for the data grid view cell content click event
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // Method to refresh the data grid view
        private void gridRefresh()
        {
            // Clear the data source of the data grid view and rebind it to the updated account list
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = accountL;
        }


        // Class representing an account
        public class Account
        {
            // Properties of the Account class
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public Guid AccountNumber { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string Username { get; set; }

            // Method to play the theme song for the account
            public virtual void themeSong()
            {
                System.Media.SoundPlayer player = new System.Media.SoundPlayer("C:\\Users\\video\\source\\repos\\Account holders\\resources\\Theme1.wav");
                player.Play();
            }

            // Constructor for the Account class
            public Account(string firstName, string lastName, string email, string password, string username)
            {
                FirstName = firstName;
                LastName = lastName;
                Email = email;
                Password = password;
                Username = username;
                AccountNumber = Guid.NewGuid();
            }
        }
        // Class representing a premium account, inheriting from the Account class
        public class premiumAccount : Form1.Account
        {
            // Property to indicate if the account is premium
            public bool IsPremium { get; set; }
            // Override the themeSong method to play a different song for premium accounts
            public override void themeSong()
            {
                System.Media.SoundPlayer player = new System.Media.SoundPlayer("C:\\Users\\video\\source\\repos\\Account holders\\resources\\Theme2.wav");
                player.Play();
            }

            // Constructor for the premiumAccount class
            public premiumAccount(string firstName, string lastName, string email, string password, string username, bool isPremium)
                : base(firstName, lastName, email, password, username + "*")
            {
                IsPremium = true;
            }
        }

        // Event handler for the checkbox checked changed event
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        // Event handler for the Play Theme button click event
        private void ThemeButton_Click(object sender, EventArgs e)
        {
            // Check if any row is selected in the data grid view
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected row and retrieve the account object from it
                var selectedRow = dataGridView1.SelectedRows[0];
                // Cast the DataBoundItem to Account type
                var accountToPlay = (Account)selectedRow.DataBoundItem;
                // Call the themeSong method of the selected account to play its theme song
                accountToPlay.themeSong();
            }
            // If no row is selected, show a message box
            else
            {
                MessageBox.Show("Please select an account to play the song.");
            }
        }
    }

    // Class to show a prompt dialog for user input
    public static class Prompt
    {
        // Method to show a dialog with a text input field
        public static string ShowDialog(string text, string caption)
        {
            // Create a new form for the prompt dialog
            Form prompt = new Form()
            {
                // Set the size of the prompt dialog
                Width = 500,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            // Create a label, text box, and button for the prompt dialog
            Label textLabel = new Label() { Left = 50, Top = 20, Width = 400, Text = text };
            TextBox inputBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmationButton = new Button() { Text = "Ok", Left = 350, Width = 100, Top = 70, DialogResult = DialogResult.OK };
            confirmationButton.Click += (sender, e) => { prompt.Close(); };
            // Add the label, text box, and button to the prompt dialog
            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmationButton);
            prompt.AcceptButton = confirmationButton;
            // Show the prompt dialog and return the text entered by the user
            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }
    }
}
