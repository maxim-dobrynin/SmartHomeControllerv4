using SmartHomeController;
using System.Net.NetworkInformation;
using System.Reflection;

public class Program
{
    // Globally available variables within the SmartHomeController file
    private static List<SmartDevice> devices = new List<SmartDevice>();
    static string destinationFilePath;

    // Starting point for the application
    public static void Main()
    {
        string folder = "Data";
        string filename = "smarttdevices.csv";
        destinationFilePath = CopyDataToWorkingDir(folder, filename);

        LoadSmartDevices(destinationFilePath);

        MainMenu();
    }

    // Copy csv file from the Data folder to the path
    // C:\Users\user profile\source\repos\SmartHomeControllerv4\SmartHomeControllerv4\bin\Debug\net8.0
    // Note that this method overwrites the csv file stored in the "net8.0" folder
    

    



    public static string CopyDataToWorkingDir(string folder, string filename)
    {
        // Define the source and destination paths
        string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
        string sourceFilePath = Path.Combine(projectDirectory, folder, filename);
        string destinationFilepath = Path.Combine(Environment.CurrentDirectory, filename);

        if (File.Exists(sourceFilePath))
        {
            File.Copy(sourceFilePath, destinationFilepath, true);
        }
        else
        {
            Console.WriteLine("File not found");
        }
        // Return the path to the copied file
        return destinationFilepath;
    }

    public static void LoadSmartDevices(string destinationFilePath)
    {
        using (var reader = new StreamReader(destinationFilePath))
        {
            // Skip the header line
            reader.ReadLine();
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');

                if (values[6].Length == 0)
                {
                    values[6] = "0";
                }
                
                
                if (values[7].Length == 0)
                {
                    values[7] = "0";
                }

                if (values[8].Length == 0)
                {
                    values[8] = "0";
                }

                // read each value into the relevant variable
                int deviceID = int.Parse(values[0]);
                string deviceType = values[1];
                string deviceName = values[2];
                double brightness = Convert.ToDouble(values[3]); 
                string colour = values[4];
                string cameraResolution = values[5];
                double currentTemp = Convert.ToDouble(values[6]);
                double targetTemp = Convert.ToDouble(values[7]);
                int volume = int.Parse(values[8]);

                // Create an instance of Smart device
                SmartDevice device = null;
                switch (deviceType)
                {
                    case "SmartLight":
                        device = new SmartLight(deviceID, deviceName, brightness, colour);
                        break;
                    case "SmartSecurtiyCamera":
                        device = new SmartSecurityCamera(deviceID, deviceName, cameraResolution);
                        break;
                    case "SmartThermostat":
                        device = new SmartThermostat(deviceID, deviceName, currentTemp, targetTemp);
                        break;
                    case "SmartSpeaker":
                        device = new SmartSpeaker(deviceID, deviceName, volume);
                        break;
                }
            }
        }
        
    }
    
    public static void MainMenu()
            {
                while (true)
                {
                    Console.WriteLine("Main Menu:");
                    Console.WriteLine("1. Install new device");
                    Console.WriteLine("2. Control a device");
                    Console.WriteLine("3. View all devices");
                    Console.WriteLine("4. Exit");

                    Console.Write("Choose an option: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            //InstallDeviceMenu();
                            break;
                        case "2":
                            //ControlDevicesMenu();
                            break;
                        case "3":
                            //ViewAllDevices();
                            break;
                        case "4":
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
            }



}
