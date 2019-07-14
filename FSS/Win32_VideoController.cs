using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;

namespace FSS
{
    // Den här videon är källan till allt:
    // https://www.youtube.com/watch?v=rou471Evuzc
    // Och här är all dokumentation kring den!
    // https://docs.microsoft.com/sv-se/windows/win32/cimwin32prov/computer-system-hardware-classes

    // Här verkar man kunna läsa ut användning av ström. Om jag kan få ut grafikkortets användning så kanske jag kan dra några slutsatser..
    // https://docs.microsoft.com/sv-se/windows/win32/cimwin32prov/win32-voltageprobe

    // Ett tredje försök kan vara värt det:
    // https://docs.microsoft.com/sv-se/windows/win32/cimwin32prov/cim-pcvideocontroller

    // De här killarna har skrivit tonvis med kod för att stödja olika processorer, moderkort och grafikkort. Men de gav upp 2016..
    // https://github.com/openhardwaremonitor/openhardwaremonitor
    //  ...det pekar åt att det inte är fullt så enkelt att vimsa fram grafikprocessorns upptagenhet eller känna på dess temperatur..
    // 
    // TODO: Ta en titt på dessa, de jobbar på det nu: (De har tagit koden från openhardwaremonitor och fortsatt med!)
    // https://github.com/matteofabbri/HardwareProviders
    //   ...utan att ha provat det så låter det som de säger "kräver admin mode" på flera av funktionerna, tex. WMI som nedan!

    public static class MSAcpi_ThermalZoneTemperature
    {
        public static List<T> GetComponent<T>(string name)
        {
            ManagementObjectSearcher mos = new ManagementObjectSearcher("root\\WMI", "SELECT * FROM MSAcpi_ThermalZoneTemperature");

            ManagementObjectCollection moc = mos.Get();
            List<T> lst = new List<T>();

            Console.WriteLine(name + ":");

            // NOTE: I get access denied right here!
            foreach (ManagementObject mo in moc)
            {
                Object o = mo[name];
                if (o != null)
                {
                    T val = (T)o;

                    lst.Add(val);

                    Console.WriteLine("+-->" + val);
                }
            }

            return lst;
        }

        public static List<double> CurrentTemperature()
        {
            return GetComponent<double>("CurrentTemperature");
        }
    }

    /**
     * 
     * Starta perfmon från windows sök, där finns miljarders grejer att iterera, bla. .NET grejerna jag kodat nedan.
     *  https://stackoverflow.com/questions/12224181/how-can-i-read-the-gpu-load
     * 
     */
    public static class Win32_VideoController
    {
        /**
         * Fetch a list with the values of the named property. You must know the return type <T> and the name of the property.
         * 
         * https://docs.microsoft.com/sv-se/windows/win32/cimwin32prov/win32-videocontroller
         * 
         */
        public static List<T> GetComponent<T>(string name)
        {
            ManagementObjectSearcher mos = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_VideoController");

            ManagementObjectCollection moc = mos.Get();
            List<T> lst = new List<T>();

            Console.WriteLine(name + ":");
            foreach (ManagementObject mo in moc)
            {
                Object o = mo[name];
                if (o != null)
                {
                    T val = (T)o;

                    lst.Add(val);

                    Console.WriteLine("+-->" + val);
                }
            }

            return lst;
        }

        public static List<UInt16> AcceleratorCapabilities()
        {
            return GetComponent<UInt16>("AcceleratorCapabilities");
        }
        public static List<string> AdapterCompatibility()
        {
            return GetComponent<string>("AdapterCompatibility");
        }
        public static List<string> AdapterDACType()
        {
            return GetComponent<string>("AdapterDACType");
        }
        public static List<UInt32> AdapterRAM()
        {
            return GetComponent<UInt32>("AdapterRAM");
        }

        /*
         * The value in paranthesis:
            Other(1)
            Unknown(2)
            Running/Full Power(3)
            Warning (4)
            In Test (5)
            Not Applicable (6)
            Power Off (7)
            Off Line (8)
            Off Duty (9)
            Degraded (10)
            Not Installed (11)
            Install Error (12)
            Power Save - Unknown (13)  The device is known to be in a power save mode, but its exact status is unknown.
            Power Save - Low Power Mode (14)  The device is in a power save state but still functioning, and may exhibit degraded performance.
            Power Save - Standby (15)  The device is not functioning, but could be brought to full power quickly.
            Power Cycle (16)
            Power Save - Warning (17) The device is in a warning state, though also in a power save mode.
            Paused (18)
            Not Ready (19)
            Not Configured (20)
            Quiesced (21) The device is quiet.
        */
        public static List<UInt16> Availability()
        {
            return GetComponent<UInt16>("Availability");
        }
        public static List<string> CapabilityDescriptions()
        {
            return GetComponent<string>("CapabilityDescriptions");
        }
        public static List<string> Caption()
        {
            return GetComponent<string>("Caption");
        }
        public static List<UInt32> ColorTableEntries()
        {
            return GetComponent<UInt32>("ColorTableEntries");
        }

        // ...

        public static List<UInt32> CurrentBitsPerPixel()
        {
            return GetComponent<UInt32>("CurrentBitsPerPixel");
        }
        public static List<UInt32> CurrentHorizontalResolution()
        {
            return GetComponent<UInt32>("CurrentHorizontalResolution");
        }
        public static List<UInt64> CurrentNumberOfColors()
        {
            return GetComponent<UInt64>("CurrentNumberOfColors");
        }

        // ...

        public static List<UInt32> CurrentRefreshRate()
        {
            return GetComponent<UInt32>("CurrentRefreshRate");
        }

        // ...

        public static List<string> Description()
        {
            return GetComponent<string>("Description");
        }

        // ...

        public static List<UInt16> PowerManagementCapabilities()
        {
            return GetComponent<UInt16>("PowerManagementCapabilities");
        }
        public static List<string> Status()
        {
            return GetComponent<string>("Status");
        }

        public static List<UInt16> StatusInfo()
        {
            return GetComponent<UInt16>("StatusInfo");
        }
        public static List<string> VideoProcessor()
        {
            return GetComponent<string>("VideoProcessor");
        }
    }

    /*[Dynamic, Provider("CIMWin32"), UUID("{1008CCF1-7BFF-11D2-AAD2-006008C78BC7}"), AMENDMENT]
    class Win32_VideoController : CIM_PCVideoController
    {
        uint16 AcceleratorCapabilities[];
        string AdapterCompatibility;
        string AdapterDACType;
        uint32 AdapterRAM;
        uint16 Availability;
        string CapabilityDescriptions[];
        string Caption;
        uint32 ColorTableEntries;
        uint32 ConfigManagerErrorCode;
        boolean ConfigManagerUserConfig;
        string CreationClassName;
        uint32 CurrentBitsPerPixel;
        uint32 CurrentHorizontalResolution;
        uint64 CurrentNumberOfColors;
        uint32 CurrentNumberOfColumns;
        uint32 CurrentNumberOfRows;
        uint32 CurrentRefreshRate;
        uint16 CurrentScanMode;
        uint32 CurrentVerticalResolution;
        string Description;
        string DeviceID;
        uint32 DeviceSpecificPens;
        uint32 DitherType;
        datetime DriverDate;
        string DriverVersion;
        boolean ErrorCleared;
        string ErrorDescription;
        uint32 ICMIntent;
        uint32 ICMMethod;
        string InfFilename;
        string InfSection;
        datetime InstallDate;
        string InstalledDisplayDrivers;
        uint32 LastErrorCode;
        uint32 MaxMemorySupported;
        uint32 MaxNumberControlled;
        uint32 MaxRefreshRate;
        uint32 MinRefreshRate;
        boolean Monochrome;
        string Name;
        uint16 NumberOfColorPlanes;
        uint32 NumberOfVideoPages;
        string PNPDeviceID;
        uint16 PowerManagementCapabilities[];
        boolean PowerManagementSupported;
        uint16 ProtocolSupported;
        uint32 ReservedSystemPaletteEntries;
        uint32 SpecificationVersion;
        string Status;
        uint16 StatusInfo;
        string SystemCreationClassName;
        string SystemName;
        uint32 SystemPaletteEntries;
        datetime TimeOfLastReset;
        uint16 VideoArchitecture;
        uint16 VideoMemoryType;
        uint16 VideoMode;
        string VideoModeDescription;
        string VideoProcessor;
    };*/
}
