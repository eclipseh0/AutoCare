using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace PMSapp
{
    public interface IDataBaseManager
    {
        bool ValidateUser(string username, string password);
        bool RegisterUser(string username, string password);
        bool AddCarToUser(string username, CarGeneration car);
        List<CarGeneration> GetUserCars(string username);
        bool RemoveCarFromUser(string username, CarGeneration car);
        void SaveMaintenanceData(string username, CarGeneration car, Dictionary<string, string> statuses, Dictionary<string, string> descriptions, Dictionary<string, string> imagePaths, string notes, string totalCost, Dictionary<string, string> additionalImagePaths, Dictionary<string, string> alerts);
        Dictionary<string, string> LoadMaintenanceData(string username, CarGeneration car);
    }

    public class DataBaseManager : IDataBaseManager
    {
        private readonly string connectionString;

        public DataBaseManager()
        {
            connectionString = "Server=localhost;Database=pmsapp_db;Uid=root;Pwd=;";
        }

        public bool ValidateUser(string username, string password)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        long count = (long)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in ValidateUser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool RegisterUser(string username, string password)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Username already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in RegisterUser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool AddCarToUser(string username, CarGeneration car)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Cars (Username, Brand, Model, GenerationName, OwnerName, PlateNumber) VALUES (@Username, @Brand, @Model, @GenerationName, @OwnerName, @PlateNumber)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Brand", car.Brand);
                        cmd.Parameters.AddWithValue("@Model", car.Model);
                        cmd.Parameters.AddWithValue("@GenerationName", car.DisplayName);
                        cmd.Parameters.AddWithValue("@OwnerName", car.OwnerName);
                        cmd.Parameters.AddWithValue("@PlateNumber", car.PlateNumber);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in AddCarToUser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public List<CarGeneration> GetUserCars(string username)
        {
            var cars = new List<CarGeneration>();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Brand, Model, GenerationName, OwnerName, PlateNumber FROM Cars WHERE Username = @Username";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cars.Add(new CarGeneration(
                                    brand: reader["Brand"].ToString(),
                                    model: reader["Model"].ToString(),
                                    displayName: reader["GenerationName"] != DBNull.Value ? reader["GenerationName"].ToString() : "",
                                    ownerName: reader["OwnerName"] != DBNull.Value ? reader["OwnerName"].ToString() : "",
                                    plateNumber: reader["PlateNumber"] != DBNull.Value ? reader["PlateNumber"].ToString() : ""
                                ));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in GetUserCars: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return cars;
        }

        public bool RemoveCarFromUser(string username, CarGeneration car)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Cars WHERE Username = @Username AND Brand = @Brand AND Model = @Model AND GenerationName = @GenerationName AND OwnerName = @OwnerName AND PlateNumber = @PlateNumber";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Brand", car.Brand);
                        cmd.Parameters.AddWithValue("@Model", car.Model);
                        cmd.Parameters.AddWithValue("@GenerationName", car.DisplayName);
                        cmd.Parameters.AddWithValue("@OwnerName", car.OwnerName);
                        cmd.Parameters.AddWithValue("@PlateNumber", car.PlateNumber);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in RemoveCarFromUser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void SaveMaintenanceData(string username, CarGeneration car, Dictionary<string, string> statuses, Dictionary<string, string> descriptions, Dictionary<string, string> imagePaths, string notes, string totalCost, Dictionary<string, string> additionalImagePaths, Dictionary<string, string> alerts)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                INSERT INTO CarMaintenance (
                    Username, Brand, Model, GenerationName,
                    FrontImagePath, FrontDescription,
                    DriverSideImagePath, DriverSideDescription,
                    PassengerSideImagePath, PassengerSideDescription,
                    BackImagePath, BackDescription,
                    OdometerReading,
                    CheckEngine, TirePressure, Oil, Coolant, Brakes, ABS, Airbag, Battery, OilLow,
                    EngineOilStatus, EngineOilDescription,
                    TransmissionStatus, TransmissionDescription,
                    BrakeStatus, BrakeDescription,
                    PowerSteeringStatus, PowerSteeringDescription,
                    WiperStatus, WiperDescription,
                    CoolantStatus, CoolantDescription,
                    SerpentineStatus, SerpentineDescription,
                    AlternatorStatus, AlternatorDescription,
                    AirStatus, AirDescription,
                    FuelStatus, FuelDescription,
                    OilStatus, OilDescription,
                    LFrontTireStatus, LFrontTireDescription,
                    LRearTireStatus, LRearTireDescription,
                    RFrontTireStatus, RFrontTireDescription,
                    RRearTireStatus, RRearTireDescription,
                    EmergencyBrakeStatus, EmergencyBrakeDescription,
                    FrontWiperBladesStatus, FrontWiperBladesDescription,
                    RearWiperBladesStatus, RearWiperBladesDescription,
                    Notes, AdditionalImage1Path, AdditionalImage2Path, TotalCost, SavedDate
                ) VALUES (
                    @Username, @Brand, @Model, @GenerationName,
                    @FrontImagePath, @FrontDescription,
                    @DriverSideImagePath, @DriverSideDescription,
                    @PassengerSideImagePath, @PassengerSideDescription,
                    @BackImagePath, @BackDescription,
                    @OdometerReading,
                    @CheckEngine, @TirePressure, @Oil, @Coolant, @Brakes, @ABS, @Airbag, @Battery, @OilLow,
                    @EngineOilStatus, @EngineOilDescription,
                    @TransmissionStatus, @TransmissionDescription,
                    @BrakeStatus, @BrakeDescription,
                    @PowerSteeringStatus, @PowerSteeringDescription,
                    @WiperStatus, @WiperDescription,
                    @CoolantStatus, @CoolantDescription,
                    @SerpentineStatus, @SerpentineDescription,
                    @AlternatorStatus, @AlternatorDescription,
                    @AirStatus, @AirDescription,
                    @FuelStatus, @FuelDescription,
                    @OilStatus, @OilDescription,
                    @LFrontTireStatus, @LFrontTireDescription,
                    @LRearTireStatus, @LRearTireDescription,
                    @RFrontTireStatus, @RFrontTireDescription,
                    @RRearTireStatus, @RRearTireDescription,
                    @EmergencyBrakeStatus, @EmergencyBrakeDescription,
                    @FrontWiperBladesStatus, @FrontWiperBladesDescription,
                    @RearWiperBladesStatus, @RearWiperBladesDescription,
                    @Notes, @AdditionalImage1Path, @AdditionalImage2Path, @TotalCost, CURRENT_TIMESTAMP
                )
                ON DUPLICATE KEY UPDATE
                    Username = @Username,
                    Brand = @Brand,
                    Model = @Model,
                    GenerationName = @GenerationName,
                    FrontImagePath = @FrontImagePath,
                    FrontDescription = @FrontDescription,
                    DriverSideImagePath = @DriverSideImagePath,
                    DriverSideDescription = @DriverSideDescription,
                    PassengerSideImagePath = @PassengerSideImagePath,
                    PassengerSideDescription = @PassengerSideDescription,
                    BackImagePath = @BackImagePath,
                    BackDescription = @BackDescription,
                    OdometerReading = @OdometerReading,
                    CheckEngine = @CheckEngine,
                    TirePressure = @TirePressure,
                    Oil = @Oil,
                    Coolant = @Coolant,
                    Brakes = @Brakes,
                    ABS = @ABS,
                    Airbag = @Airbag,
                    Battery = @Battery,
                    OilLow = @OilLow,
                    EngineOilStatus = @EngineOilStatus,
                    EngineOilDescription = @EngineOilDescription,
                    TransmissionStatus = @TransmissionStatus,
                    TransmissionDescription = @TransmissionDescription,
                    BrakeStatus = @BrakeStatus,
                    BrakeDescription = @BrakeDescription,
                    PowerSteeringStatus = @PowerSteeringStatus,
                    PowerSteeringDescription = @PowerSteeringDescription,
                    WiperStatus = @WiperStatus,
                    WiperDescription = @WiperDescription,
                    CoolantStatus = @CoolantStatus,
                    CoolantDescription = @CoolantDescription,
                    SerpentineStatus = @SerpentineStatus,
                    SerpentineDescription = @SerpentineDescription,
                    AlternatorStatus = @AlternatorStatus,
                    AlternatorDescription = @AlternatorDescription,
                    AirStatus = @AirStatus,
                    AirDescription = @AirDescription,
                    FuelStatus = @FuelStatus,
                    FuelDescription = @FuelDescription,
                    OilStatus = @OilStatus,
                    OilDescription = @OilDescription,
                    LFrontTireStatus = @LFrontTireStatus,
                    LFrontTireDescription = @LFrontTireDescription,
                    LRearTireStatus = @LRearTireStatus,
                    LRearTireDescription = @LRearTireDescription,
                    RFrontTireStatus = @RFrontTireStatus,
                    RFrontTireDescription = @RFrontTireDescription,
                    RRearTireStatus = @RRearTireStatus,
                    RRearTireDescription = @RRearTireDescription,
                    EmergencyBrakeStatus = @EmergencyBrakeStatus,
                    EmergencyBrakeDescription = @EmergencyBrakeDescription,
                    FrontWiperBladesStatus = @FrontWiperBladesStatus,
                    FrontWiperBladesDescription = @FrontWiperBladesDescription,
                    RearWiperBladesStatus = @RearWiperBladesStatus,
                    RearWiperBladesDescription = @RearWiperBladesDescription,
                    Notes = @Notes,
                    AdditionalImage1Path = @AdditionalImage1Path,
                    AdditionalImage2Path = @AdditionalImage2Path,
                    TotalCost = @TotalCost,
                    SavedDate = CURRENT_TIMESTAMP;";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Brand", car.Brand ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Model", car.Model ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@GenerationName", car.DisplayName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FrontImagePath", imagePaths.GetValueOrDefault("Front") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FrontDescription", descriptions.GetValueOrDefault("Front") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DriverSideImagePath", imagePaths.GetValueOrDefault("DriverSide") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DriverSideDescription", descriptions.GetValueOrDefault("DriverSide") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PassengerSideImagePath", imagePaths.GetValueOrDefault("PassengerSide") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PassengerSideDescription", descriptions.GetValueOrDefault("PassengerSide") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@BackImagePath", imagePaths.GetValueOrDefault("Back") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@BackDescription", descriptions.GetValueOrDefault("Back") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@OdometerReading", descriptions.GetValueOrDefault("OdometerReading") ?? (object)DBNull.Value);
                        cmd.Parameters.Add("@CheckEngine", MySqlDbType.Byte).Value = alerts.ContainsKey("CheckEngine") ? Convert.ToByte(alerts["CheckEngine"]) : 0;
                        cmd.Parameters.Add("@TirePressure", MySqlDbType.Byte).Value = alerts.ContainsKey("TirePressure") ? Convert.ToByte(alerts["TirePressure"]) : 0;
                        cmd.Parameters.Add("@Oil", MySqlDbType.Byte).Value = alerts.ContainsKey("Oil") ? Convert.ToByte(alerts["Oil"]) : 0;
                        cmd.Parameters.Add("@Coolant", MySqlDbType.Byte).Value = alerts.ContainsKey("Coolant") ? Convert.ToByte(alerts["Coolant"]) : 0;
                        cmd.Parameters.Add("@Brakes", MySqlDbType.Byte).Value = alerts.ContainsKey("Brakes") ? Convert.ToByte(alerts["Brakes"]) : 0;
                        cmd.Parameters.Add("@ABS", MySqlDbType.Byte).Value = alerts.ContainsKey("ABS") ? Convert.ToByte(alerts["ABS"]) : 0;
                        cmd.Parameters.Add("@Airbag", MySqlDbType.Byte).Value = alerts.ContainsKey("Airbag") ? Convert.ToByte(alerts["Airbag"]) : 0;
                        cmd.Parameters.Add("@Battery", MySqlDbType.Byte).Value = alerts.ContainsKey("Battery") ? Convert.ToByte(alerts["Battery"]) : 0;
                        cmd.Parameters.Add("@OilLow", MySqlDbType.Byte).Value = alerts.ContainsKey("OilLow") ? Convert.ToByte(alerts["OilLow"]) : 0;
                        cmd.Parameters.AddWithValue("@EngineOilStatus", statuses.GetValueOrDefault("EngineOil") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@EngineOilDescription", descriptions.GetValueOrDefault("EngineOil") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TransmissionStatus", statuses.GetValueOrDefault("Transmission") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TransmissionDescription", descriptions.GetValueOrDefault("Transmission") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@BrakeStatus", statuses.GetValueOrDefault("Brake") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@BrakeDescription", descriptions.GetValueOrDefault("Brake") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PowerSteeringStatus", statuses.GetValueOrDefault("PowerSteering") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PowerSteeringDescription", descriptions.GetValueOrDefault("PowerSteering") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@WiperStatus", statuses.GetValueOrDefault("Wiper") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@WiperDescription", descriptions.GetValueOrDefault("Wiper") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CoolantStatus", statuses.GetValueOrDefault("Coolant") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CoolantDescription", descriptions.GetValueOrDefault("Coolant") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SerpentineStatus", statuses.GetValueOrDefault("Serpentine") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SerpentineDescription", descriptions.GetValueOrDefault("Serpentine") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AlternatorStatus", statuses.GetValueOrDefault("Alternator") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AlternatorDescription", descriptions.GetValueOrDefault("Alternator") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AirStatus", statuses.GetValueOrDefault("Air") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AirDescription", descriptions.GetValueOrDefault("Air") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FuelStatus", statuses.GetValueOrDefault("Fuel") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FuelDescription", descriptions.GetValueOrDefault("Fuel") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@OilStatus", statuses.GetValueOrDefault("Oil") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@OilDescription", descriptions.GetValueOrDefault("Oil") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LFrontTireStatus", statuses.GetValueOrDefault("LFrontTire") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LFrontTireDescription", descriptions.GetValueOrDefault("LFrontTire") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LRearTireStatus", statuses.GetValueOrDefault("LRearTire") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@LRearTireDescription", descriptions.GetValueOrDefault("LRearTire") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RFrontTireStatus", statuses.ContainsKey("RFrontTire") && !string.IsNullOrEmpty(statuses["RFrontTire"]) ? statuses["RFrontTire"] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RFrontTireDescription", descriptions.GetValueOrDefault("RFrontTire") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RRearTireStatus", statuses.ContainsKey("RRearTire") && !string.IsNullOrEmpty(statuses["RRearTire"]) ? statuses["RRearTire"] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RRearTireDescription", descriptions.GetValueOrDefault("RRearTire") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@EmergencyBrakeStatus", statuses.GetValueOrDefault("EmergencyBrake") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@EmergencyBrakeDescription", descriptions.GetValueOrDefault("EmergencyBrake") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FrontWiperBladesStatus", statuses.GetValueOrDefault("FrontWiperBlades") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FrontWiperBladesDescription", descriptions.GetValueOrDefault("FrontWiperBlades") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RearWiperBladesStatus", statuses.GetValueOrDefault("RearWiperBlades") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@RearWiperBladesDescription", descriptions.GetValueOrDefault("RearWiperBlades") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AdditionalImage1Path", additionalImagePaths.GetValueOrDefault("Additional1") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AdditionalImage2Path", additionalImagePaths.GetValueOrDefault("Additional2") ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TotalCost", totalCost ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in SaveMaintenanceData: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
        public Dictionary<string, string> LoadMaintenanceData(string username, CarGeneration car)
        {
            var data = new Dictionary<string, string>();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM CarMaintenance WHERE Username = @Username AND Brand = @Brand AND Model = @Model AND GenerationName = @GenerationName ORDER BY SavedDate DESC LIMIT 1";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Brand", car.Brand);
                        cmd.Parameters.AddWithValue("@Model", car.Model);
                        cmd.Parameters.AddWithValue("@GenerationName", car.DisplayName);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                data["FrontImagePath"] = reader["FrontImagePath"] != DBNull.Value ? reader["FrontImagePath"].ToString() : "";
                                data["FrontDescription"] = reader["FrontDescription"] != DBNull.Value ? reader["FrontDescription"].ToString() : "";
                                data["DriverSideImagePath"] = reader["DriverSideImagePath"] != DBNull.Value ? reader["DriverSideImagePath"].ToString() : "";
                                data["DriverSideDescription"] = reader["DriverSideDescription"] != DBNull.Value ? reader["DriverSideDescription"].ToString() : "";
                                data["PassengerSideImagePath"] = reader["PassengerSideImagePath"] != DBNull.Value ? reader["PassengerSideImagePath"].ToString() : "";
                                data["PassengerSideDescription"] = reader["PassengerSideDescription"] != DBNull.Value ? reader["PassengerSideDescription"].ToString() : "";
                                data["BackImagePath"] = reader["BackImagePath"] != DBNull.Value ? reader["BackImagePath"].ToString() : "";
                                data["BackDescription"] = reader["BackDescription"] != DBNull.Value ? reader["BackDescription"].ToString() : "";
                                data["OdometerReading"] = reader["OdometerReading"] != DBNull.Value ? reader["OdometerReading"].ToString() : "";
                                data["CheckEngine"] = reader["CheckEngine"] != DBNull.Value ? reader["CheckEngine"].ToString() : "0";
                                data["TirePressure"] = reader["TirePressure"] != DBNull.Value ? reader["TirePressure"].ToString() : "0";
                                data["Oil"] = reader["Oil"] != DBNull.Value ? reader["Oil"].ToString() : "0";
                                data["Coolant"] = reader["Coolant"] != DBNull.Value ? reader["Coolant"].ToString() : "0";
                                data["Brakes"] = reader["Brakes"] != DBNull.Value ? reader["Brakes"].ToString() : "0";
                                data["ABS"] = reader["ABS"] != DBNull.Value ? reader["ABS"].ToString() : "0";
                                data["Airbag"] = reader["Airbag"] != DBNull.Value ? reader["Airbag"].ToString() : "0";
                                data["Battery"] = reader["Battery"] != DBNull.Value ? reader["Battery"].ToString() : "0";
                                data["OilLow"] = reader["OilLow"] != DBNull.Value ? reader["OilLow"].ToString() : "0";
                                data["EngineOilStatus"] = reader["EngineOilStatus"] != DBNull.Value ? reader["EngineOilStatus"].ToString() : "";
                                data["EngineOilDescription"] = reader["EngineOilDescription"] != DBNull.Value ? reader["EngineOilDescription"].ToString() : "";
                                data["TransmissionStatus"] = reader["TransmissionStatus"] != DBNull.Value ? reader["TransmissionStatus"].ToString() : "";
                                data["TransmissionDescription"] = reader["TransmissionDescription"] != DBNull.Value ? reader["TransmissionDescription"].ToString() : "";
                                data["BrakeStatus"] = reader["BrakeStatus"] != DBNull.Value ? reader["BrakeStatus"].ToString() : "";
                                data["BrakeDescription"] = reader["BrakeDescription"] != DBNull.Value ? reader["BrakeDescription"].ToString() : "";
                                data["PowerSteeringStatus"] = reader["PowerSteeringStatus"] != DBNull.Value ? reader["PowerSteeringStatus"].ToString() : "";
                                data["PowerSteeringDescription"] = reader["PowerSteeringDescription"] != DBNull.Value ? reader["PowerSteeringDescription"].ToString() : "";
                                data["WiperStatus"] = reader["WiperStatus"] != DBNull.Value ? reader["WiperStatus"].ToString() : "";
                                data["WiperDescription"] = reader["WiperDescription"] != DBNull.Value ? reader["WiperDescription"].ToString() : "";
                                data["CoolantStatus"] = reader["CoolantStatus"] != DBNull.Value ? reader["CoolantStatus"].ToString() : "";
                                data["CoolantDescription"] = reader["CoolantDescription"] != DBNull.Value ? reader["CoolantDescription"].ToString() : "";
                                data["SerpentineStatus"] = reader["SerpentineStatus"] != DBNull.Value ? reader["SerpentineStatus"].ToString() : "";
                                data["SerpentineDescription"] = reader["SerpentineDescription"] != DBNull.Value ? reader["SerpentineDescription"].ToString() : "";
                                data["AlternatorStatus"] = reader["AlternatorStatus"] != DBNull.Value ? reader["AlternatorStatus"].ToString() : "";
                                data["AlternatorDescription"] = reader["AlternatorDescription"] != DBNull.Value ? reader["AlternatorDescription"].ToString() : "";
                                data["AirStatus"] = reader["AirStatus"] != DBNull.Value ? reader["AirStatus"].ToString() : "";
                                data["AirDescription"] = reader["AirDescription"] != DBNull.Value ? reader["AirDescription"].ToString() : "";
                                data["FuelStatus"] = reader["FuelStatus"] != DBNull.Value ? reader["FuelStatus"].ToString() : "";
                                data["FuelDescription"] = reader["FuelDescription"] != DBNull.Value ? reader["FuelDescription"].ToString() : "";
                                data["OilStatus"] = reader["OilStatus"] != DBNull.Value ? reader["OilStatus"].ToString() : "";
                                data["OilDescription"] = reader["OilDescription"] != DBNull.Value ? reader["OilDescription"].ToString() : "";
                                data["LFrontTireStatus"] = reader["LFrontTireStatus"] != DBNull.Value ? reader["LFrontTireStatus"].ToString() : "";
                                data["LFrontTireDescription"] = reader["LFrontTireDescription"] != DBNull.Value ? reader["LFrontTireDescription"].ToString() : "";
                                data["LRearTireStatus"] = reader["LRearTireStatus"] != DBNull.Value ? reader["LRearTireStatus"].ToString() : "";
                                data["LRearTireDescription"] = reader["LRearTireDescription"] != DBNull.Value ? reader["LRearTireDescription"].ToString() : "";
                                data["RFrontTireStatus"] = reader["RFrontTireStatus"] != DBNull.Value ? reader["RFrontTireStatus"].ToString() : "";
                                data["RFrontTireDescription"] = reader["RFrontTireDescription"] != DBNull.Value ? reader["RFrontTireDescription"].ToString() : "";
                                data["RRearTireStatus"] = reader["RRearTireStatus"] != DBNull.Value ? reader["RRearTireStatus"].ToString() : "";
                                data["RRearTireDescription"] = reader["RRearTireDescription"] != DBNull.Value ? reader["RRearTireDescription"].ToString() : "";
                                data["EmergencyBrakeStatus"] = reader["EmergencyBrakeStatus"] != DBNull.Value ? reader["EmergencyBrakeStatus"].ToString() : "";
                                data["EmergencyBrakeDescription"] = reader["EmergencyBrakeDescription"] != DBNull.Value ? reader["EmergencyBrakeDescription"].ToString() : "";
                                data["FrontWiperBladesStatus"] = reader["FrontWiperBladesStatus"] != DBNull.Value ? reader["FrontWiperBladesStatus"].ToString() : "";
                                data["FrontWiperBladesDescription"] = reader["FrontWiperBladesDescription"] != DBNull.Value ? reader["FrontWiperBladesDescription"].ToString() : "";
                                data["RearWiperBladesStatus"] = reader["RearWiperBladesStatus"] != DBNull.Value ? reader["RearWiperBladesStatus"].ToString() : "";
                                data["RearWiperBladesDescription"] = reader["RearWiperBladesDescription"] != DBNull.Value ? reader["RearWiperBladesDescription"].ToString() : "";
                                data["Notes"] = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "";
                                data["AdditionalImage1Path"] = reader["AdditionalImage1Path"] != DBNull.Value ? reader["AdditionalImage1Path"].ToString() : "";
                                data["AdditionalImage2Path"] = reader["AdditionalImage2Path"] != DBNull.Value ? reader["AdditionalImage2Path"].ToString() : "";
                                data["TotalCost"] = reader["TotalCost"] != DBNull.Value ? reader["TotalCost"].ToString() : "";
                                data["SavedDate"] = reader["SavedDate"] != DBNull.Value ? reader["SavedDate"].ToString() : ""; // Added
                            }
                            else
                            {
                                MessageBox.Show("No data found for this car.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error in LoadMaintenanceData: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return data;
        }
    }
}