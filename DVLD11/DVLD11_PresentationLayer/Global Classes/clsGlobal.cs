using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DVLD11_PresentationLayer.Global_Classes
{
    internal static class clsGlobal
    {
        private static string KeyPath = @"SOFTWARE\DVLD1\DataLogin";
        private static string ValueName = "LoginCurrentUser";
        private static string Delimiter = "#//#";

        private static string FullKeyPath = $"HKEY_CURRENT_USER\\{KeyPath}";

        public static bool IsValueDeleted()
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                using (RegistryKey key = baseKey.OpenSubKey(KeyPath, writable: true))
                {
                    if (key == null) return false;

                    key.DeleteValue(ValueName);
                    return true;
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("UnauthorizedAccessException: Run the program with administrative privileges.");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool RememberUsernameAndPassword(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return IsValueDeleted();
            }

            string valueData = FormatCredentials(username, password);

            try
            {
                Registry.SetValue(FullKeyPath, ValueName, valueData, RegistryValueKind.String);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }
    
        public static bool GetStoredCredential(ref string username, ref string password)
        {         
            try
            {
                string Value = Registry.GetValue(FullKeyPath, ValueName, null) as string;

                if (string.IsNullOrEmpty(Value)) return false;

                ParseCredentials(Value, ref username, ref password);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        private static string FormatCredentials(string username, string password)
        {
            return $"{username}{Delimiter}{password}";
        }

        private static void ParseCredentials(string value, ref string username, ref string password)
        {
            string[] result = value.Split(new[] { Delimiter }, StringSplitOptions.None);

            username = result[0];
            password = result[1];            
        }
    }
}