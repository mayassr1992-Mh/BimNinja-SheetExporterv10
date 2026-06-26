using BimNinja.Licensing;
using System;
using System.Windows;

namespace BimNinja.SheetExporter.UI
{
    public partial class TrialLicenseWindow : Window
    {
        private readonly LicenseManager _licenseManager;

        public TrialLicenseWindow(LicenseManager licenseManager)
        {
            InitializeComponent();
            _licenseManager = licenseManager;
            HardwareIdBox.Text = licenseManager.GetHardwareId();
            UpdateTrialStatus();
        }

        private void UpdateTrialStatus()
        {
            int days = _licenseManager.DaysRemaining();
            if (_licenseManager.IsTrial())
            {
                if (days > 0)
                    TrialStatusText.Text = "Trial expires in " + days + " day(s).";
                else
                    TrialStatusText.Text = "Trial has expired. Enter a license key.";
            }
            else
            {
                TrialStatusText.Text = "License is activated. Thank you!";
            }
        }

        private void CopyIdBtn_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(HardwareIdBox.Text);
            MessageBox.Show("Hardware ID copied.", "Copied", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void StartTrialBtn_Click(object sender, RoutedEventArgs e)
        {
            _licenseManager.StartTrial(14);
            UpdateTrialStatus();
            MessageBox.Show("Trial started! 14 days to evaluate.", "Trial Started", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void ActivateBtn_Click(object sender, RoutedEventArgs e)
        {
            string key = LicenseKeyBox.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Please enter a license key.", "No Key", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_licenseManager.ActivateLicense(key))
            {
                MessageBox.Show("License activated!", "Activated", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Invalid license key.", "Invalid", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
