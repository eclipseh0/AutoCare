using System;
using System.Collections.Generic;
using System.Drawing;
using iTextSharp.text.pdf;
using iTextImage = iTextSharp.text.Image;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PMSapp
{
    public partial class FormSummary : Form
    {
        private readonly string username;
        private readonly CarGeneration selectedCar;
        private readonly IDataBaseManager dbManager;

        public FormSummary(string username, CarGeneration selectedCar, IDataBaseManager dbManager)
        {
            InitializeComponent();
            this.username = username ?? throw new ArgumentNullException(nameof(username));
            this.selectedCar = selectedCar ?? throw new ArgumentNullException(nameof(selectedCar));
            this.dbManager = dbManager ?? throw new ArgumentNullException(nameof(dbManager));
            this.Text = $"Maintenance Summary for {selectedCar.Brand} {selectedCar.Model} {selectedCar.DisplayName}";
            LoadSummaryData();
            this.Shown += (s, e) => { panel1.AutoScroll = true; panel1.AutoScrollPosition = new Point(0, 0); };
        }

        private bool IsChecked(string key, Dictionary<string, string> data)
        {
            if (!data.ContainsKey(key) || data[key] == null)
                return false;

            string val = data[key].Trim().ToLower();
            return val == "1" || val == "true" || val == "yes";
        }

        private void LoadSummaryData()
        {
            try
            {
                // Fetch data from Cars table
                string ownerName = "Unknown";
                string plateNumber = "Unknown";
                using (var conn = new MySqlConnection("Server=localhost;Database=pmsapp_db;Uid=root;Pwd=;"))
                {
                    conn.Open();
                    string query = "SELECT OwnerName, PlateNumber FROM Cars WHERE Username = @Username AND Brand = @Brand AND Model = @Model AND GenerationName = @GenerationName";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Brand", selectedCar.Brand);
                        cmd.Parameters.AddWithValue("@Model", selectedCar.Model);
                        cmd.Parameters.AddWithValue("@GenerationName", selectedCar.DisplayName);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                ownerName = reader["OwnerName"] != DBNull.Value ? reader["OwnerName"].ToString() : "Unknown";
                                plateNumber = reader["PlateNumber"] != DBNull.Value ? reader["PlateNumber"].ToString() : "Unknown";
                            }
                        }
                    }
                }

                // Update Vehicle Information labels
                label82.Text = ownerName; // [Owner Name]
                label81.Text = $"{selectedCar.Brand} {selectedCar.Model} {selectedCar.DisplayName}"; // [Vehicle Name]
                label80.Text = plateNumber; // [Plate Number]

                // Fetch maintenance data
                var maintenanceData = dbManager.LoadMaintenanceData(username, selectedCar);
                if (maintenanceData.Count > 0)
                {
                    // Update Date/Time
                    label79.Text = maintenanceData.GetValueOrDefault("SavedDate", "N/A"); // [Date/Time]

                    // Update Odometer Reading
                    label78.Text = maintenanceData.GetValueOrDefault("OdometerReading", "N/A"); // [Odometer Reading]

                    // Update Dashboard Alerts
                    StringBuilder alerts = new StringBuilder();
                    alerts.AppendLine($"Check Engine: {(IsChecked("CheckEngine", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Tire Pressure: {(IsChecked("TirePressure", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Oil: {(IsChecked("Oil", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Coolant: {(IsChecked("Coolant", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Brakes: {(IsChecked("Brakes", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"ABS: {(IsChecked("ABS", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Airbag: {(IsChecked("Airbag", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Battery: {(IsChecked("Battery", maintenanceData) ? "On" : "Off")}");
                    alerts.AppendLine($"Oil Low: {(IsChecked("OilLow", maintenanceData) ? "On" : "Off")}");
                    label83.Text = alerts.ToString(); // [alerts]

                    // Update Fluids
                    label10.Text = maintenanceData.GetValueOrDefault("EngineOilStatus", "N/A"); // Engine Oil Status
                    label15.Text = $"Description: {maintenanceData.GetValueOrDefault("EngineOilDescription", "N/A")}";
                    label16.Text = maintenanceData.GetValueOrDefault("TransmissionStatus", "N/A"); // Transmission Status
                    label17.Text = $"Description: {maintenanceData.GetValueOrDefault("TransmissionDescription", "N/A")}";
                    label22.Text = maintenanceData.GetValueOrDefault("BrakeStatus", "N/A"); // Brake Status
                    label23.Text = $"Description: {maintenanceData.GetValueOrDefault("BrakeDescription", "N/A")}";
                    label14.Text = maintenanceData.GetValueOrDefault("PowerSteeringStatus", "N/A"); // Power Steering Status
                    label20.Text = $"Description: {maintenanceData.GetValueOrDefault("PowerSteeringDescription", "N/A")}";
                    label28.Text = maintenanceData.GetValueOrDefault("WiperStatus", "N/A"); // Wiper Status
                    label29.Text = $"Description: {maintenanceData.GetValueOrDefault("WiperDescription", "N/A")}";
                    label25.Text = maintenanceData.GetValueOrDefault("CoolantStatus", "N/A"); // Coolant Status
                    label26.Text = $"Description: {maintenanceData.GetValueOrDefault("CoolantDescription", "N/A")}";

                    // Update Belts
                    label34.Text = maintenanceData.GetValueOrDefault("SerpentineStatus", "N/A"); // Serpentine Status
                    label35.Text = $"Description: {maintenanceData.GetValueOrDefault("SerpentineDescription", "N/A")}";
                    label31.Text = maintenanceData.GetValueOrDefault("AlternatorStatus", "N/A"); // Alternator Status
                    label32.Text = $"Description: {maintenanceData.GetValueOrDefault("AlternatorDescription", "N/A")}";

                    // Update Filters
                    label44.Text = maintenanceData.GetValueOrDefault("AirStatus", "N/A"); // Air Status
                    label45.Text = $"Description: {maintenanceData.GetValueOrDefault("AirDescription", "N/A")}";
                    label41.Text = maintenanceData.GetValueOrDefault("FuelStatus", "N/A"); // Fuel Status
                    label42.Text = $"Description: {maintenanceData.GetValueOrDefault("FuelDescription", "N/A")}";
                    label38.Text = maintenanceData.GetValueOrDefault("OilStatus", "N/A"); // Oil Status
                    label39.Text = $"Description: {maintenanceData.GetValueOrDefault("OilDescription", "N/A")}";

                    // Update Tires
                    label55.Text = maintenanceData.GetValueOrDefault("LFrontTireStatus", "N/A"); // L Front Status
                    label56.Text = $"Description: {maintenanceData.GetValueOrDefault("LFrontTireDescription", "N/A")}";
                    label52.Text = maintenanceData.GetValueOrDefault("LRearTireStatus", "N/A"); // L Rear Status
                    label53.Text = $"Description: {maintenanceData.GetValueOrDefault("LRearTireDescription", "N/A")}";
                    label48.Text = maintenanceData.GetValueOrDefault("RFrontTireStatus", "N/A"); // R Front Status
                    label50.Text = $"Description: {maintenanceData.GetValueOrDefault("RFrontTireDescription", "N/A")}";
                    label59.Text = maintenanceData.GetValueOrDefault("RRearTireStatus", "N/A"); // R Rear Status
                    label60.Text = $"Description: {maintenanceData.GetValueOrDefault("RRearTireDescription", "N/A")}";

                    // Update Safety
                    label68.Text = maintenanceData.GetValueOrDefault("EmergencyBrakeStatus", "N/A"); // Emergency Brake Status
                    label69.Text = $"Description: {maintenanceData.GetValueOrDefault("EmergencyBrakeDescription", "N/A")}";
                    label65.Text = maintenanceData.GetValueOrDefault("FrontWiperBladesStatus", "N/A"); // Front Wiper Blades Status
                    label66.Text = $"Description: {maintenanceData.GetValueOrDefault("FrontWiperBladesDescription", "N/A")}";
                    label62.Text = maintenanceData.GetValueOrDefault("RearWiperBladesStatus", "N/A"); // Rear Wiper Blades Status
                    label63.Text = $"Description: {maintenanceData.GetValueOrDefault("RearWiperBladesDescription", "N/A")}";

                    // Update Others
                    label72.Text = $"Description: {maintenanceData.GetValueOrDefault("Notes", "N/A")}"; // Notes
                    label76.Text = maintenanceData.GetValueOrDefault("TotalCost", "N/A"); // Total Cost

                    // Load Images
                    LoadImage(pictureBox1, maintenanceData.GetValueOrDefault("FrontImagePath", ""));
                    LoadImage(pictureBox2, maintenanceData.GetValueOrDefault("BackImagePath", ""));
                    LoadImage(pictureBox3, maintenanceData.GetValueOrDefault("PassengerSideImagePath", ""));
                    LoadImage(pictureBox4, maintenanceData.GetValueOrDefault("DriverSideImagePath", ""));
                    LoadImage(pictureBox5, maintenanceData.GetValueOrDefault("AdditionalImage1Path", ""));
                    LoadImage(pictureBox6, maintenanceData.GetValueOrDefault("AdditionalImage2Path", ""));
                }
                else
                {
                    MessageBox.Show("No maintenance data found for this vehicle.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Set defaults if no maintenance data
                    label79.Text = "N/A"; // Date/Time
                    label78.Text = "N/A"; // Odometer Reading
                    label83.Text = "No alerts available"; // Dashboard Alerts
                    label10.Text = label16.Text = label22.Text = label14.Text = label28.Text = label25.Text = "N/A";
                    label15.Text = label17.Text = label23.Text = label20.Text = label29.Text = label26.Text = "Description: N/A";
                    label34.Text = label31.Text = label44.Text = label41.Text = label38.Text = "N/A";
                    label35.Text = label32.Text = label45.Text = label42.Text = label39.Text = "Description: N/A";
                    label55.Text = label52.Text = label48.Text = label59.Text = "N/A";
                    label56.Text = label53.Text = label50.Text = label60.Text = "Description: N/A";
                    label68.Text = label65.Text = label62.Text = "N/A";
                    label69.Text = label66.Text = label63.Text = "Description: N/A";
                    label72.Text = "Description: N/A"; // Notes
                    label76.Text = "N/A"; // Total Cost
                    // Clear images
                    pictureBox1.Image = pictureBox2.Image = pictureBox3.Image = pictureBox4.Image = pictureBox5.Image = pictureBox6.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading summary data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label82.Text = label81.Text = label80.Text = label79.Text = label78.Text = "Error";
                label83.Text = "Error loading alerts";
                label10.Text = label16.Text = label22.Text = label14.Text = label28.Text = label25.Text = "Error";
                label15.Text = label17.Text = label23.Text = label20.Text = label29.Text = label26.Text = "Description: Error";
                label34.Text = label31.Text = label44.Text = label41.Text = label38.Text = "Error";
                label35.Text = label32.Text = label45.Text = label42.Text = label39.Text = "Description: Error";
                label55.Text = label52.Text = label48.Text = label59.Text = "Error";
                label56.Text = label53.Text = label50.Text = label60.Text = "Description: Error";
                label68.Text = label65.Text = label62.Text = "Error";
                label69.Text = label66.Text = label63.Text = "Description: Error";
                label72.Text = "Description: Error";
                label76.Text = "Error";
            }
        }

        private void LoadImage(PictureBox pictureBox, string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    pictureBox.Image = Image.FromFile(imagePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image {imagePath}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    pictureBox.Image = null;
                }
            }
            else
            {
                pictureBox.Image = null;
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF Files|*.pdf";
                saveDialog.Title = "Save Form Summary as PDF";
                saveDialog.FileName = "FormSummary.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveDialog.FileName;

                    // Explicitly reference iTextSharp classes
                    iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 40, 40, 40, 40);
                    iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                    doc.Open();

                    // Fonts
                    iTextSharp.text.Font titleFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 18);
                    iTextSharp.text.Font normalFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 12);

                    // Title
                    iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("FORM SUMMARY", titleFont);
                    title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    title.SpacingAfter = 20;
                    doc.Add(title);

                    // Vehicle Information
                    doc.Add(new iTextSharp.text.Paragraph("Vehicle Information", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Owner Name: {label82.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Vehicle: {label81.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Plate Number: {label80.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Date/Time: {label79.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Odometer Reading: {label78.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Dashboard Alerts
                    doc.Add(new iTextSharp.text.Paragraph("Dashboard Alerts", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph(label83.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Fluids
                    doc.Add(new iTextSharp.text.Paragraph("Fluids", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Engine Oil: {label10.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label15.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Transmission: {label16.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label17.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Brake: {label22.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label23.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Power Steering: {label14.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label20.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Wiper: {label28.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label29.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Coolant: {label25.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label26.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Belts
                    doc.Add(new iTextSharp.text.Paragraph("Belts", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Serpentine: {label34.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label35.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Alternator: {label31.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label32.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Filters
                    doc.Add(new iTextSharp.text.Paragraph("Filters", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Air: {label44.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label45.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Fuel: {label41.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label42.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Oil: {label38.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label39.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Tires
                    doc.Add(new iTextSharp.text.Paragraph("Tires", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Left Front: {label55.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label56.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Left Rear: {label52.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label53.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Right Front: {label48.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label50.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Right Rear: {label59.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label60.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Safety
                    doc.Add(new iTextSharp.text.Paragraph("Safety", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Emergency Brake: {label68.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label69.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Front Wiper Blades: {label65.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label66.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Rear Wiper Blades: {label62.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(label63.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Others
                    doc.Add(new iTextSharp.text.Paragraph("Others", titleFont));
                    doc.Add(new iTextSharp.text.Paragraph(label72.Text, normalFont));
                    doc.Add(new iTextSharp.text.Paragraph($"Total Cost: {label76.Text}", normalFont));
                    doc.Add(new iTextSharp.text.Paragraph(" "));

                    // Footer
                    iTextSharp.text.Paragraph footer = new iTextSharp.text.Paragraph($"Generated on {DateTime.Now}",
                        iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_OBLIQUE, 10));
                    footer.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                    footer.SpacingBefore = 30;
                    doc.Add(footer);

                    doc.Close();

                    MessageBox.Show("Form successfully saved as PDF!", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting form: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}