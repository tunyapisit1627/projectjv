using System;
using System.Net.NetworkInformation;
namespace projectjv.Models
{
	public class classgetmac
	{
        public static string ShowNetworkInterfaces()
        {
            IPGlobalProperties computerProperties = IPGlobalProperties.GetIPGlobalProperties();
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            string  macaddress = "";
            foreach (NetworkInterface adapter in nics)
            {
                IPInterfaceProperties properties = adapter.GetIPProperties(); //  .GetIPInterfaceProperties();
                PhysicalAddress address = adapter.GetPhysicalAddress();
                byte[] bytes = address.GetAddressBytes();
                   for (int i = 0; i < bytes.Length; i++)
                   {
                       // Display the physical address in hexadecimal.
                      macaddress+= bytes[i].ToString("X2");
                       // Insert a hyphen after each byte, unless we're at the end of the address.
                       if (i != bytes.Length - 1)
                       {
                           macaddress += "-";
                       }
                   }
                //  macaddress = BitConverter.ToString(adapter.GetPhysicalAddress().GetAddressBytes());
               
            }
            return macaddress;
        }
    }
}

