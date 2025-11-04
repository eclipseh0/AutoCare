using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PMSapp
{
    public partial class UserCarListPanel : Form
    {
        private IDataBaseManager dbManager; private string username;

        public delegate void ActionHandler();
        public event ActionHandler OnAddCarRequested;
        public event ActionHandler OnLogOutRequested;

        public UserCarListPanel(IDataBaseManager dbManager)
        {
            this.dbManager = dbManager ?? throw new ArgumentNullException(nameof(dbManager));
            InitializeComponent();
            InitializeEventHandlers();
        }

        private void InitializeEventHandlers()
        {
            if (addCarButton != null)
                addCarButton.Click += addCarButton_Click;
            if (logOutButton != null)
                logOutButton.Click += logOutButton_Click;
        }

        public void SetWelcomeUsername(string username)
        {
            this.username = username ?? throw new ArgumentNullException(nameof(username));
            welcomeLabel.Text = $"{username}'s cars:";
            this.Text = $"{username}'s Car List";
            LoadCars();
        }

        public void LoadCars()
        {
            scrollablePanel.Controls.Clear();
            int yOffset = 0;
            bool foundCars = false;

            List<CarGeneration> userCars = dbManager.GetUserCars(this.username);

            if (userCars != null && userCars.Count > 0)
            {
                foundCars = true;
                foreach (var selectedCarForDashboard in userCars)
                {
                    string carText = $"{selectedCarForDashboard.Brand} {selectedCarForDashboard.Model} {selectedCarForDashboard.DisplayName} " +
                                    $"(Owner: {selectedCarForDashboard.OwnerName}, Plate: {selectedCarForDashboard.PlateNumber})";

                    var carPanel = new Panel
                    {
                        Size = new Size(770, 80),
                        Location = new Point(10, yOffset),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    var carButton = new Button
                    {
                        Text = "🚗",
                        Font = new Font("Segoe UI", 16),
                        Size = new Size(80, 70),
                        Location = new Point(5, 5)
                    };
                    carButton.Click += (s, e) =>
                    {
                        using (var pmsForm = new PMSForm(selectedCarForDashboard, username, dbManager))
                        {
                            pmsForm.ShowDialog();
                        }
                    };

                    var carLabel = new Label
                    {
                        Text = carText,
                        Font = new Font("Segoe UI", 12),
                        AutoSize = true,
                        Location = new Point(90, 25)
                    };

                    var deleteCarButton = new Button
                    {
                        Text = "X",
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Red,
                        Size = new Size(60, 70),
                        Location = new Point(690, 5)
                    };
                    deleteCarButton.Click += (s, e) =>
                    {
                        DialogResult confirm = MessageBox.Show(
                            $"Are you sure you want to delete {carText}?",
                            "Confirm Deletion",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                        if (confirm == DialogResult.Yes)
                        {
                            if (dbManager.RemoveCarFromUser(username, selectedCarForDashboard))
                            {
                                MessageBox.Show($"{carText} deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadCars();
                            }
                            else
                            {
                                MessageBox.Show($"Failed to delete {carText}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    };

                    carPanel.Controls.Add(carButton);
                    carPanel.Controls.Add(carLabel);
                    carPanel.Controls.Add(deleteCarButton);

                    scrollablePanel.Controls.Add(carPanel);
                    yOffset += 90;
                }
            }

            if (!foundCars)
            {
                var noCarsLabel = new Label
                {
                    Text = "No cars added yet. Click 'Add Car' to begin!",
                    Font = new Font("Century Gothic", 10, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Location = new Point(230, 180)
                };
                scrollablePanel.Controls.Add(noCarsLabel);
                yOffset = 200;
            }

            scrollablePanel.AutoScrollMinSize = new Size(0, yOffset);
            scrollablePanel.Refresh();
        }

        private void addCarButton_Click(object sender, EventArgs e)
        {
            try
            {
                var addCarForm = new AddCarForm(username, dbManager);
                addCarForm.FormClosed += (s, args) => LoadCars();
                addCarForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening AddCarForm: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            try
            {
                OnLogOutRequested?.Invoke();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during logout: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}