using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PMSapp
{
    public partial class PMSForm : Form
    {
        private string username; private IDataBaseManager dbManager; private CarGeneration selectedCar;

        public PMSForm(CarGeneration car, string username, IDataBaseManager dbManager)
        {
            InitializeComponent();
            selectedCar = car ?? throw new ArgumentNullException(nameof(car));
            this.username = username ?? throw new ArgumentNullException(nameof(username));
            this.dbManager = dbManager ?? throw new ArgumentNullException(nameof(dbManager));
            InitializeEventHandlers();
            if (PrintFormBTN != null)
                PrintFormBTN.Enabled = false; // Disable View Form button initially
        }

        private void InitializeEventHandlers()
        {
            if (btnUpload1 != null) { btnUpload1.Click -= btnUpload1_Click; btnUpload1.Click += btnUpload1_Click; }
            if (btnUpload2 != null) { btnUpload2.Click -= btnUpload2_Click; btnUpload2.Click += btnUpload2_Click; }
            if (btnUpload3 != null) { btnUpload3.Click -= btnUpload3_Click; btnUpload3.Click += btnUpload3_Click; }
            if (btnUpload4 != null) { btnUpload4.Click -= btnUpload4_Click; btnUpload4.Click += btnUpload4_Click; }
            if (btnUpload5 != null) { btnUpload5.Click -= btnUpload5_Click; btnUpload5.Click += btnUpload5_Click; }
            if (btnUpload6 != null) { btnUpload6.Click -= btnUpload6_Click; btnUpload6.Click += btnUpload6_Click; }
            if (SaveDetailsBTN != null) { SaveDetailsBTN.Click -= SaveDetailsBTN_Click; SaveDetailsBTN.Click += SaveDetailsBTN_Click; }
            if (PrintFormBTN != null) { PrintFormBTN.Click -= PrintFormBTN_Click; PrintFormBTN.Click += PrintFormBTN_Click; }

            if (SaveDetailsBTN != null)
            {
                SaveDetailsBTN.Click -= SaveDetailsBTN_Click;
                SaveDetailsBTN.Click += SaveDetailsBTN_Click;
            }
            if (PrintFormBTN != null)
            {
                PrintFormBTN.Click -= PrintFormBTN_Click;
                PrintFormBTN.Click += PrintFormBTN_Click;
                PrintFormBTN.Enabled = false;
            }

            AttachChangeHandlers(this);
        }

        private void AttachChangeHandlers(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox textBox)
                    textBox.TextChanged += (s, e) => CheckFormCompletion();
                else if (ctrl is RichTextBox rtb)
                    rtb.TextChanged += (s, e) => CheckFormCompletion();
                else if (ctrl is CheckBox cb)
                    cb.CheckedChanged += (s, e) => CheckFormCompletion();
                else if (ctrl is RadioButton rb)
                    rb.CheckedChanged += (s, e) => CheckFormCompletion();

                if (ctrl.HasChildren)
                    AttachChangeHandlers(ctrl);
            }
        }

        private void CheckFormCompletion()
        {
            int totalFields = 0;
            int filledFields = 0;

            foreach (Control control in this.Controls)
            {
                CountFilledFields(control, ref totalFields, ref filledFields);
            }

            double completionRatio = totalFields > 0 ? (double)filledFields / totalFields : 0;
            bool isMostlyFilled = completionRatio >= 0.6;

            PrintFormBTN.Enabled = isMostlyFilled;
        }

        private void CountFilledFields(Control parent, ref int total, ref int filled)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // TextBoxes
                if (ctrl is TextBox textBox)
                {
                    total++;
                    if (!string.IsNullOrWhiteSpace(textBox.Text))
                        filled++;
                }

                // RichTextBoxes
                else if (ctrl is RichTextBox rtb)
                {
                    total++;
                    if (!string.IsNullOrWhiteSpace(rtb.Text))
                        filled++;
                }

                // CheckBoxes
                else if (ctrl is CheckBox cb)
                {
                    total++;
                    if (cb.Checked)
                        filled++;
                }

                // RadioButtons (group behavior)
                else if (ctrl is Panel || ctrl is GroupBox)
                {
                    var radios = ctrl.Controls.OfType<RadioButton>().ToList();
                    if (radios.Any())
                    {
                        total++;
                        if (radios.Any(r => r.Checked))
                            filled++;
                    }
                }

                // Recursive check for nested panels/tabs
                if (ctrl.HasChildren)
                    CountFilledFields(ctrl, ref total, ref filled);
            }
        }


        private void UploadImage(PictureBox pictureBox)
        {
            if (pictureBox == null)
            {
                MessageBox.Show("PictureBox is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*";
                openFileDialog.Title = "Select an Image";
                openFileDialog.Multiselect = false;
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (File.Exists(openFileDialog.FileName))
                        {
                            pictureBox.Image?.Dispose();
                            pictureBox.Image = Image.FromFile(openFileDialog.FileName);
                            pictureBox.Tag = openFileDialog.FileName;
                        }
                        else
                        {
                            MessageBox.Show("Selected file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpload1_Click(object sender, EventArgs e) => UploadImage(pictureBox1);
        private void btnUpload2_Click(object sender, EventArgs e) => UploadImage(pictureBox2);
        private void btnUpload3_Click(object sender, EventArgs e) => UploadImage(pictureBox3);
        private void btnUpload4_Click(object sender, EventArgs e) => UploadImage(pictureBox4);
        private void btnUpload5_Click(object sender, EventArgs e) => UploadImage(pictureBox5);
        private void btnUpload6_Click(object sender, EventArgs e) => UploadImage(pictureBox6);

        private void PMSForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Maintenance for {selectedCar.Brand} {selectedCar.Model} {selectedCar.DisplayName}";
            try
            {
                var data = dbManager.LoadMaintenanceData(username, selectedCar);
                if (data.Count > 0)
                {
                    // Vehicle Inspection (tabPage1)
                    if (!string.IsNullOrEmpty(data["FrontImagePath"]) && File.Exists(data["FrontImagePath"]))
                    {
                        try { pictureBox1.Image = Image.FromFile(data["FrontImagePath"]); pictureBox1.Tag = data["FrontImagePath"]; }
                        catch { pictureBox1.Image = null; }
                    }
                    richTextBox1.Text = data["FrontDescription"] ?? "";
                    if (!string.IsNullOrEmpty(data["DriverSideImagePath"]) && File.Exists(data["DriverSideImagePath"]))
                    {
                        try { pictureBox2.Image = Image.FromFile(data["DriverSideImagePath"]); pictureBox2.Tag = data["DriverSideImagePath"]; }
                        catch { pictureBox2.Image = null; }
                    }
                    richTextBox2.Text = data["DriverSideDescription"] ?? "";
                    if (!string.IsNullOrEmpty(data["PassengerSideImagePath"]) && File.Exists(data["PassengerSideImagePath"]))
                    {
                        try { pictureBox3.Image = Image.FromFile(data["PassengerSideImagePath"]); pictureBox3.Tag = data["PassengerSideImagePath"]; }
                        catch { pictureBox3.Image = null; }
                    }
                    richTextBox3.Text = data["PassengerSideDescription"] ?? "";
                    if (!string.IsNullOrEmpty(data["BackImagePath"]) && File.Exists(data["BackImagePath"]))
                    {
                        try { pictureBox4.Image = Image.FromFile(data["BackImagePath"]); pictureBox4.Tag = data["BackImagePath"]; }
                        catch { pictureBox4.Image = null; }
                    }
                    richTextBox4.Text = data["BackDescription"] ?? "";
                    TextBoxODO.Text = data["OdometerReading"] ?? "";

                    bool IsChecked(string key)
                    {
                        if (!data.ContainsKey(key) || data[key] == null)
                            return false;

                        string val = data[key].Trim().ToLower();
                        return val == "1" || val == "true" || val == "yes";
                    }

                    CheckEngineCheckBox.Checked = IsChecked("CheckEngine");
                    TirePressureCheckBox.Checked = IsChecked("TirePressure");
                    OilCheckBox.Checked = IsChecked("Oil");
                    CoolantCheckBox.Checked = IsChecked("Coolant");
                    BrakesCheckBox.Checked = IsChecked("Brakes");
                    ABSCheckBox.Checked = IsChecked("ABS");
                    AirbagCheckBox.Checked = IsChecked("Airbag");
                    BatteryCheckBox.Checked = IsChecked("Battery");
                    OilLowCheckBox.Checked = IsChecked("OilLow");

                    // Fluids (tabPage2)
                    string engineOilStatus = data["EngineOilStatus"];
                    radioEngineOilRequiresAttention.Checked = engineOilStatus == "Requires Attention";
                    radioEngineOilOK.Checked = engineOilStatus == "OK";
                    radioEngineOilFilled.Checked = engineOilStatus == "Filled";
                    radioEngineOilNA.Checked = engineOilStatus == "N/A";
                    TextBoxEngineOil.Text = data["EngineOilDescription"] ?? "";
                    string transmissionStatus = data["TransmissionStatus"];
                    radioButton4.Checked = transmissionStatus == "Requires Attention";
                    radioButton3.Checked = transmissionStatus == "OK";
                    radioButton2.Checked = transmissionStatus == "Filled";
                    radioButton1.Checked = transmissionStatus == "N/A";
                    TextBoxTransmission.Text = data["TransmissionDescription"] ?? "";
                    string brakeStatus = data["BrakeStatus"];
                    radioButton8.Checked = brakeStatus == "Requires Attention";
                    radioButton7.Checked = brakeStatus == "OK";
                    radioButton6.Checked = brakeStatus == "Filled";
                    radioButton5.Checked = brakeStatus == "N/A";
                    TextBoxBrake.Text = data["BrakeDescription"] ?? "";
                    string powerSteeringStatus = data["PowerSteeringStatus"];
                    radioButton12.Checked = powerSteeringStatus == "Requires Attention";
                    radioButton11.Checked = powerSteeringStatus == "OK";
                    radioButton10.Checked = powerSteeringStatus == "Filled";
                    radioButton9.Checked = powerSteeringStatus == "N/A";
                    TextBoxPowerSteering.Text = data["PowerSteeringDescription"] ?? "";
                    string wiperStatus = data["WiperStatus"];
                    radioButton16.Checked = wiperStatus == "Requires Attention";
                    radioButton15.Checked = wiperStatus == "OK";
                    radioButton14.Checked = wiperStatus == "Filled";
                    radioButton13.Checked = wiperStatus == "N/A";
                    TextBoxWiper.Text = data["WiperDescription"] ?? "";
                    string coolantStatus = data["CoolantStatus"];
                    radioButton20.Checked = coolantStatus == "Requires Attention";
                    radioButton19.Checked = coolantStatus == "OK";
                    radioButton18.Checked = coolantStatus == "Filled";
                    radioButton17.Checked = coolantStatus == "N/A";
                    TextBoxCoolant.Text = data["CoolantDescription"] ?? "";
                    // Belts (tabPage3)
                    string serpentineStatus = data["SerpentineStatus"];
                    radioButton24.Checked = serpentineStatus == "Requires Attention";
                    radioButton23.Checked = serpentineStatus == "OK";
                    radioButton21.Checked = serpentineStatus == "N/A";
                    TextBoxSerpentine.Text = data["SerpentineDescription"] ?? "";
                    string alternatorStatus = data["AlternatorStatus"];
                    radioButton28.Checked = alternatorStatus == "Requires Attention";
                    radioButton27.Checked = alternatorStatus == "OK";
                    radioButton25.Checked = alternatorStatus == "N/A";
                    TextBoxAlternator.Text = data["AlternatorDescription"] ?? "";
                    // Filters (tabPage5)
                    string airStatus = data["AirStatus"];
                    radioButton32.Checked = airStatus == "Requires Attention";
                    radioButton31.Checked = airStatus == "OK";
                    radioButton29.Checked = airStatus == "N/A";
                    TextBoxAir.Text = data["AirDescription"] ?? "";
                    string fuelStatus = data["FuelStatus"];
                    radioButton36.Checked = fuelStatus == "Requires Attention";
                    radioButton35.Checked = fuelStatus == "OK";
                    radioButton33.Checked = fuelStatus == "N/A";
                    TextBoxFuel.Text = data["FuelDescription"] ?? "";
                    string oilStatus = data["OilStatus"];
                    radioButton40.Checked = oilStatus == "Requires Attention";
                    radioButton39.Checked = oilStatus == "OK";
                    radioButton37.Checked = oilStatus == "N/A";
                    TextBoxOil.Text = data["OilDescription"] ?? "";
                    // Tires (tabPage6)
                    string lFrontTireStatus = data["LFrontTireStatus"];
                    radioButton44.Checked = lFrontTireStatus == "Requires Attention";
                    radioButton43.Checked = lFrontTireStatus == "OK";
                    radioButton41.Checked = lFrontTireStatus == "N/A";
                    TextBoxLFront.Text = data["LFrontTireDescription"] ?? "";
                    string lRearTireStatus = data["LRearTireStatus"];
                    radioButton48.Checked = lRearTireStatus == "Requires Attention";
                    radioButton47.Checked = lRearTireStatus == "OK";
                    radioButton45.Checked = lRearTireStatus == "N/A";
                    TextBoxLRear.Text = data["LRearTireDescription"] ?? "";
                    string rFrontTireStatus = data["RFrontTireStatus"];
                    radioButton60.Checked = rFrontTireStatus == "Requires Attention";
                    radioButton59.Checked = rFrontTireStatus == "OK";
                    radioButton50.Checked = rFrontTireStatus == "Filled";
                    radioButton57.Checked = rFrontTireStatus == "N/A";
                    TextBoxRFront.Text = data["RFrontTireDescription"] ?? "";
                    string rRearTireStatus = data["RRearTireStatus"];
                    radioButton68.Checked = rRearTireStatus == "Requires Attention";
                    radioButton67.Checked = rRearTireStatus == "OK";
                    radioButton54.Checked = rRearTireStatus == "Filled";
                    radioButton65.Checked = rRearTireStatus == "N/A";
                    TextBoxRRear.Text = data["RRearTireDescription"] ?? "";
                    // Safety (tabPage7)
                    string emergencyBrakeStatus = data["EmergencyBrakeStatus"];
                    radioButton80.Checked = emergencyBrakeStatus == "Requires Attention";
                    radioButton79.Checked = emergencyBrakeStatus == "OK";
                    radioButton77.Checked = emergencyBrakeStatus == "N/A";
                    TextBoxEmergencyBrake.Text = data["EmergencyBrakeDescription"] ?? "";
                    string frontWiperBladesStatus = data["FrontWiperBladesStatus"];
                    radioButton76.Checked = frontWiperBladesStatus == "Requires Attention";
                    radioButton75.Checked = frontWiperBladesStatus == "OK";
                    radioButton62.Checked = frontWiperBladesStatus == "Filled";
                    radioButton73.Checked = frontWiperBladesStatus == "N/A";
                    TextBoxFrontWiperBlades.Text = data["FrontWiperBladesDescription"] ?? "";
                    string rearWiperBladesStatus = data["RearWiperBladesStatus"];
                    radioButton72.Checked = rearWiperBladesStatus == "Requires Attention";
                    radioButton71.Checked = rearWiperBladesStatus == "OK";
                    radioButton69.Checked = rearWiperBladesStatus == "N/A";
                    TextBoxRearWiperBlades.Text = data["RearWiperBladesDescription"] ?? "";
                    // Other (tabPage8)
                    TextBoxNotes.Text = data["Notes"] ?? "";
                    TextBoxCost.Text = data["TotalCost"] ?? "";
                    if (!string.IsNullOrEmpty(data["AdditionalImage1Path"]) && File.Exists(data["AdditionalImage1Path"]))
                    {
                        try { pictureBox5.Image = Image.FromFile(data["AdditionalImage1Path"]); pictureBox5.Tag = data["AdditionalImage1Path"]; }
                        catch { pictureBox5.Image = null; }
                    }
                    if (!string.IsNullOrEmpty(data["AdditionalImage2Path"]) && File.Exists(data["AdditionalImage2Path"]))
                    {
                        try { pictureBox6.Image = Image.FromFile(data["AdditionalImage2Path"]); pictureBox6.Tag = data["AdditionalImage2Path"]; }
                        catch { pictureBox6.Image = null; }
                    }

                    CheckFormCompletion();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading maintenance data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveDetailsBTN_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, string> statuses = new Dictionary<string, string>();
                Dictionary<string, string> descriptions = new Dictionary<string, string>();
                Dictionary<string, string> imagePaths = new Dictionary<string, string>();
                Dictionary<string, string> additionalImagePaths = new Dictionary<string, string>();
                Dictionary<string, string> alerts = new Dictionary<string, string>();
                StringBuilder debugLog = new StringBuilder();

                // Vehicle Inspection (tabPage1)
                if (pictureBox1 == null) debugLog.AppendLine("Warning: pictureBox1 (Front) is null");
                imagePaths["Front"] = pictureBox1?.Tag as string ?? "";
                descriptions["Front"] = richTextBox1?.Text ?? "";
                if (pictureBox2 == null) debugLog.AppendLine("Warning: pictureBox2 (DriverSide) is null");
                imagePaths["DriverSide"] = pictureBox2?.Tag as string ?? "";
                descriptions["DriverSide"] = richTextBox2?.Text ?? "";
                if (pictureBox3 == null) debugLog.AppendLine("Warning: pictureBox3 (PassengerSide) is null");
                imagePaths["PassengerSide"] = pictureBox3?.Tag as string ?? "";
                descriptions["PassengerSide"] = richTextBox3?.Text ?? "";
                if (pictureBox4 == null) debugLog.AppendLine("Warning: pictureBox4 (Back) is null");
                imagePaths["Back"] = pictureBox4?.Tag as string ?? "";
                descriptions["Back"] = richTextBox4?.Text ?? "";
                if (TextBoxODO == null) debugLog.AppendLine("Warning: TextBoxODO is null");
                descriptions["OdometerReading"] = TextBoxODO?.Text ?? "";
                if (CheckEngineCheckBox == null) debugLog.AppendLine("Warning: CheckEngineCheckBox is null");
                alerts["CheckEngine"] = CheckEngineCheckBox?.Checked == true ? "1" : "0";
                if (TirePressureCheckBox == null) debugLog.AppendLine("Warning: TirePressureCheckBox is null");
                alerts["TirePressure"] = TirePressureCheckBox?.Checked == true ? "1" : "0";
                if (OilCheckBox == null) debugLog.AppendLine("Warning: OilCheckBox is null");
                alerts["Oil"] = OilCheckBox?.Checked == true ? "1" : "0";
                if (CoolantCheckBox == null) debugLog.AppendLine("Warning: CoolantCheckBox is null");
                alerts["Coolant"] = CoolantCheckBox?.Checked == true ? "1" : "0";
                if (BrakesCheckBox == null) debugLog.AppendLine("Warning: BrakesCheckBox is null");
                alerts["Brakes"] = BrakesCheckBox?.Checked == true ? "1" : "0";
                if (ABSCheckBox == null) debugLog.AppendLine("Warning: ABSCheckBox is null");
                alerts["ABS"] = ABSCheckBox?.Checked == true ? "1" : "0";
                if (AirbagCheckBox == null) debugLog.AppendLine("Warning: AirbagCheckBox is null");
                alerts["Airbag"] = AirbagCheckBox?.Checked == true ? "1" : "0";
                if (BatteryCheckBox == null) debugLog.AppendLine("Warning: BatteryCheckBox is null");
                alerts["Battery"] = BatteryCheckBox?.Checked == true ? "1" : "0";
                if (OilLowCheckBox == null) debugLog.AppendLine("Warning: OilLowCheckBox is null");
                alerts["OilLow"] = OilLowCheckBox?.Checked == true ? "1" : "0";

                // Fluids (tabPage2)
                statuses["EngineOil"] = radioEngineOilRequiresAttention.Checked ? "Requires Attention" :
                                        radioEngineOilOK.Checked ? "OK" :
                                        radioEngineOilFilled.Checked ? "Filled" :
                                        radioEngineOilNA.Checked ? "N/A" : "";
                descriptions["EngineOil"] = TextBoxEngineOil?.Text ?? "";
                statuses["Transmission"] = radioButton4.Checked ? "Requires Attention" :
                                          radioButton3.Checked ? "OK" :
                                          radioButton2.Checked ? "Filled" :
                                          radioButton1.Checked ? "N/A" : "";
                descriptions["Transmission"] = TextBoxTransmission?.Text ?? "";
                statuses["Brake"] = radioButton8.Checked ? "Requires Attention" :
                                    radioButton7.Checked ? "OK" :
                                    radioButton6.Checked ? "Filled" :
                                    radioButton5.Checked ? "N/A" : "";
                descriptions["Brake"] = TextBoxBrake?.Text ?? "";
                statuses["PowerSteering"] = radioButton12.Checked ? "Requires Attention" :
                                            radioButton11.Checked ? "OK" :
                                            radioButton10.Checked ? "Filled" :
                                            radioButton9.Checked ? "N/A" : "";
                descriptions["PowerSteering"] = TextBoxPowerSteering?.Text ?? "";
                statuses["Wiper"] = radioButton16.Checked ? "Requires Attention" :
                                    radioButton15.Checked ? "OK" :
                                    radioButton14.Checked ? "Filled" :
                                    radioButton13.Checked ? "N/A" : "";
                descriptions["Wiper"] = TextBoxWiper?.Text ?? "";
                statuses["Coolant"] = radioButton20.Checked ? "Requires Attention" :
                                      radioButton19.Checked ? "OK" :
                                      radioButton18.Checked ? "Filled" :
                                      radioButton17.Checked ? "N/A" : "";
                descriptions["Coolant"] = TextBoxCoolant?.Text ?? "";

                // Belts (tabPage3)
                statuses["Serpentine"] = radioButton24.Checked ? "Requires Attention" :
                                         radioButton23.Checked ? "OK" :
                                         radioButton21.Checked ? "N/A" : "";
                descriptions["Serpentine"] = TextBoxSerpentine?.Text ?? "";
                statuses["Alternator"] = radioButton28.Checked ? "Requires Attention" :
                                         radioButton27.Checked ? "OK" :
                                         radioButton25.Checked ? "N/A" : "";
                descriptions["Alternator"] = TextBoxAlternator?.Text ?? "";

                // Filters (tabPage5)
                statuses["Air"] = radioButton32.Checked ? "Requires Attention" :
                                  radioButton31.Checked ? "OK" :
                                  radioButton29.Checked ? "N/A" : "";
                descriptions["Air"] = TextBoxAir?.Text ?? "";
                statuses["Fuel"] = radioButton36.Checked ? "Requires Attention" :
                                   radioButton35.Checked ? "OK" :
                                   radioButton33.Checked ? "N/A" : "";
                descriptions["Fuel"] = TextBoxFuel?.Text ?? "";
                statuses["Oil"] = radioButton40.Checked ? "Requires Attention" :
                                  radioButton39.Checked ? "OK" :
                                  radioButton37.Checked ? "N/A" : "";
                descriptions["Oil"] = TextBoxOil?.Text ?? "";

                // Tires (tabPage6)
                statuses["LFrontTire"] = radioButton44.Checked ? "Requires Attention" :
                                         radioButton43.Checked ? "OK" :
                                         radioButton41.Checked ? "N/A" : "";
                descriptions["LFrontTire"] = TextBoxLFront?.Text ?? "";
                statuses["LRearTire"] = radioButton48.Checked ? "Requires Attention" :
                                        radioButton47.Checked ? "OK" :
                                        radioButton45.Checked ? "N/A" : "";
                descriptions["LRearTire"] = TextBoxLRear?.Text ?? "";
                statuses["RFrontTire"] = radioButton60.Checked ? "Requires Attention" :
                                         radioButton59.Checked ? "OK" :
                                         radioButton57.Checked ? "N/A" : "";
                descriptions["RFrontTire"] = TextBoxRFront?.Text ?? "";
                statuses["RRearTire"] = radioButton68.Checked ? "Requires Attention" :
                                        radioButton67.Checked ? "OK" :
                                        radioButton65.Checked ? "N/A" : "";
                descriptions["RRearTire"] = TextBoxRRear?.Text ?? "";

                // Safety (tabPage7)
                statuses["EmergencyBrake"] = radioButton80.Checked ? "Requires Attention" :
                                             radioButton79.Checked ? "OK" :
                                             radioButton77.Checked ? "N/A" : "";
                descriptions["EmergencyBrake"] = TextBoxEmergencyBrake?.Text ?? "";
                statuses["FrontWiperBlades"] = radioButton76.Checked ? "Requires Attention" :
                                               radioButton75.Checked ? "OK" :
                                               radioButton62.Checked ? "Filled" :
                                               radioButton73.Checked ? "N/A" : "";
                descriptions["FrontWiperBlades"] = TextBoxFrontWiperBlades?.Text ?? "";
                statuses["RearWiperBlades"] = radioButton72.Checked ? "Requires Attention" :
                                              radioButton71.Checked ? "OK" :
                                              radioButton69.Checked ? "N/A" : "";
                descriptions["RearWiperBlades"] = TextBoxRearWiperBlades?.Text ?? "";

                // Other (tabPage8)
                string notes = TextBoxNotes?.Text ?? "";
                string totalCost = TextBoxCost?.Text ?? "";
                if (pictureBox5 == null) debugLog.AppendLine("Warning: pictureBox5 (Additional1) is null");
                additionalImagePaths["Additional1"] = pictureBox5?.Tag as string ?? "";
                if (pictureBox6 == null) debugLog.AppendLine("Warning: pictureBox6 (Additional2) is null");
                additionalImagePaths["Additional2"] = pictureBox6?.Tag as string ?? "";

                // Add SavedDate
                string savedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                descriptions["SavedDate"] = savedDate;


                // Save data
                dbManager.SaveMaintenanceData(username, selectedCar, statuses, descriptions, imagePaths, notes, totalCost, additionalImagePaths, alerts);

                CheckFormCompletion();

                MessageBox.Show("Maintenance data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving maintenance data: {ex.Message}\nStackTrace: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintFormBTN_Click(object sender, EventArgs e)
        {
            try
            {
                using (var formSummary = new FormSummary(username, selectedCar, dbManager))
                {
                    formSummary.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening FormSummary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}