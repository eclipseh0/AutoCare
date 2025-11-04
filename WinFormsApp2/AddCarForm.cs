using System;
using System.Windows.Forms;

namespace PMSapp
{
    public partial class AddCarForm : Form
    {
        private string username; private IDataBaseManager dbManager;

        public AddCarForm(string username, IDataBaseManager dbManager)
        {
            this.username = username ?? throw new ArgumentNullException(nameof(username));
            this.dbManager = dbManager ?? throw new ArgumentNullException(nameof(dbManager));
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(400, 400);
            this.Text = "Add Car";
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblBrand = new Label
            {
                Text = "Brand:",
                Location = new Point(50, 50),
                Size = new Size(100, 23)
            };
            var txtBrand = new TextBox
            {
                Location = new Point(150, 50),
                Size = new Size(200, 23),
                Name = "txtBrand"
            };

            var lblModel = new Label
            {
                Text = "Model:",
                Location = new Point(50, 100),
                Size = new Size(100, 23)
            };
            var txtModel = new TextBox
            {
                Location = new Point(150, 100),
                Size = new Size(200, 23),
                Name = "txtModel"
            };

            var lblGeneration = new Label
            {
                Text = "Generation:",
                Location = new Point(50, 150),
                Size = new Size(100, 23)
            };
            var txtGeneration = new TextBox
            {
                Location = new Point(150, 150),
                Size = new Size(200, 23),
                Name = "txtGeneration"
            };

            var lblOwnerName = new Label
            {
                Text = "Owner Name:",
                Location = new Point(50, 200),
                Size = new Size(100, 23)
            };
            var txtOwnerName = new TextBox
            {
                Location = new Point(150, 200),
                Size = new Size(200, 23),
                Name = "txtOwnerName"
            };

            var lblPlateNumber = new Label
            {
                Text = "Plate Number:",
                Location = new Point(50, 250),
                Size = new Size(100, 23)
            };
            var txtPlateNumber = new TextBox
            {
                Location = new Point(150, 250),
                Size = new Size(200, 23),
                Name = "txtPlateNumber"
            };

            var btnSave = new Button
            {
                Text = "Save",
                Location = new Point(150, 300),
                Size = new Size(75, 23),
                Name = "btnSave"
            };
            btnSave.Click += (s, e) =>
            {
                string brand = txtBrand.Text.Trim();
                string model = txtModel.Text.Trim();
                string generation = txtGeneration.Text.Trim();
                string ownerName = txtOwnerName.Text.Trim();
                string plateNumber = txtPlateNumber.Text.Trim();

                if (string.IsNullOrEmpty(brand) || string.IsNullOrEmpty(model) ||
                    string.IsNullOrEmpty(generation) || string.IsNullOrEmpty(ownerName) ||
                    string.IsNullOrEmpty(plateNumber))
                {
                    MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var car = new CarGeneration(brand, model, generation, ownerName, plateNumber);
                if (dbManager.AddCarToUser(username, car))
                {
                    MessageBox.Show("Car added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add car.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(230, 300),
                Size = new Size(75, 23),
                Name = "btnCancel"
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(lblBrand);
            this.Controls.Add(txtBrand);
            this.Controls.Add(lblModel);
            this.Controls.Add(txtModel);
            this.Controls.Add(lblGeneration);
            this.Controls.Add(txtGeneration);
            this.Controls.Add(lblOwnerName);
            this.Controls.Add(txtOwnerName);
            this.Controls.Add(lblPlateNumber);
            this.Controls.Add(txtPlateNumber);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }
    }

}