using System;
using System.Text;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    public class BarcodeScanner
    {
        private StringBuilder barcodeBuffer = new StringBuilder();
        private DateTime lastKeyPress = DateTime.Now;
        private const int SCAN_TIMEOUT_MS = 100;
        
        public event EventHandler<string> BarcodeScanned;
        
        private Form parentForm;
        
        public BarcodeScanner(Form form)
        {
            parentForm = form;
        }
        
        public void StartListening()
        {
            if (parentForm != null)
            {
                parentForm.KeyPreview = true;
                parentForm.KeyPress += OnKeyPress;
            }
        }
        
        public void StopListening()
        {
            if (parentForm != null)
            {
                parentForm.KeyPress -= OnKeyPress;
            }
        }
        
        private void OnKeyPress(object sender, KeyPressEventArgs e)
        {
            var now = DateTime.Now;
            
            // إذا مر وقت طويل، ابدأ من جديد
            if ((now - lastKeyPress).TotalMilliseconds > SCAN_TIMEOUT_MS)
            {
                barcodeBuffer.Clear();
            }
            
            lastKeyPress = now;
            
            if (e.KeyChar == '\r' || e.KeyChar == '\n')
            {
                // انتهى المسح
                if (barcodeBuffer.Length > 0)
                {
                    string barcode = barcodeBuffer.ToString();
                    barcodeBuffer.Clear();
                    ProcessBarcode(barcode);
                    e.Handled = true;
                }
            }
            else
            {
                barcodeBuffer.Append(e.KeyChar);
            }
        }
        
        private void ProcessBarcode(string barcode)
        {
            // صوت تأكيد
            System.Media.SystemSounds.Beep.Play();
            
            // إطلاق الحدث
            BarcodeScanned?.Invoke(this, barcode);
        }
        
        public static void PlaySuccessSound()
        {
            System.Media.SystemSounds.Asterisk.Play();
        }
        
        public static void PlayErrorSound()
        {
            System.Media.SystemSounds.Hand.Play();
        }
    }
}
