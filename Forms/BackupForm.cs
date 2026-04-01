using System;
using System.IO;
using System.Windows.Forms;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class BackupForm : Form
    {
        public BackupForm()
        {
            InitializeComponent();
        }

        private void BackupForm_Load(object sender, EventArgs e)
        {
            LoadBackupInfo();
            LoadBackupList();
            FormSmartHelper.SetTabOrderRightToLeft(this);
            UpdateHotkeyLabels();
        }

        private void LoadBackupInfo()
        {
            try
            {
                // عرض معلومات قاعدة البيانات
                lblDatabaseSize.Text = $"حجم قاعدة البيانات: {BackupManager.GetDatabaseSize()}";
                lblBackupFolder.Text = $"مجلد النسخ الاحتياطي:\n{BackupManager.GetBackupFolder()}";

                DateTime? lastBackup = BackupManager.GetLastBackupDate();
                lblLastBackup.Text = lastBackup.HasValue
                    ? $"آخر نسخة احتياطية: {lastBackup.Value:yyyy-MM-dd HH:mm}"
                    : "آخر نسخة احتياطية: غير متوفر";

                bool shouldRemind = BackupManager.ShouldRemindBackup(7);
                lblBackupReminder.Visible = shouldRemind;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المعلومات: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBackupList()
        {
            try
            {
                lstBackups.Items.Clear();
                
                string[] backups = BackupManager.GetAvailableBackups();
                
                if (backups.Length == 0)
                {
                    lstBackups.Items.Add("لا توجد نسخ احتياطية");
                    lstBackups.Tag = new string[0];
                }
                else
                {
                    foreach (string backup in backups)
                    {
                        FileInfo fileInfo = new FileInfo(backup);
                        string displayText = $"{fileInfo.Name}  |  {fileInfo.LastWriteTime:yyyy/MM/dd HH:mm}  |  {FormatFileSize(fileInfo.Length)}";
                        lstBackups.Items.Add(displayText);
                    }
                    // حفظ المسارات الكاملة مرة واحدة بعد انتهاء الحلقة
                    lstBackups.Tag = backups;
                }

                lblBackupCount.Text = $"عدد النسخ الاحتياطية: {backups.Length}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل قائمة النسخ: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} B";
            else if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:F2} KB";
            else if (bytes < 1024 * 1024 * 1024)
                return $"{bytes / (1024.0 * 1024.0):F2} MB";
            else
                return $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
        }

        private void btnCreateBackup_Click(object sender, EventArgs e)
        {
            try
            {
                btnCreateBackup.Enabled = false;
                Cursor = Cursors.WaitCursor;
                
                string message;
                bool success = BackupManager.CreateBackup(out message);
                
                if (success)
                {
                    MessageBox.Show(message, "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBackupList();
                    LoadBackupInfo();
                }
                else
                {
                    MessageBox.Show(message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreateBackup.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstBackups.SelectedIndex < 0)
                {
                    MessageBox.Show("الرجاء اختيار نسخة احتياطية للاستعادة", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string[] backups = lstBackups.Tag as string[];
                if (backups == null || backups.Length == 0 || lstBackups.SelectedIndex >= backups.Length)
                {
                    MessageBox.Show("لا توجد نسخ احتياطية صالحة", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string selectedBackup = backups[lstBackups.SelectedIndex];

                if (!File.Exists(selectedBackup))
                {
                    MessageBox.Show($"ملف النسخة الاحتياطية غير موجود:\n{selectedBackup}", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                btnRestore.Enabled = false;
                Cursor = Cursors.WaitCursor;

                string message;
                bool success = BackupManager.RestoreBackup(selectedBackup, out message);

                if (success)
                {
                    MessageBox.Show(message + "\n\nسيتم إغلاق البرنامج الآن. أعد تشغيله يدوياً.",
                        "تمت الاستعادة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show(message, "خطأ في الاستعادة", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ غير متوقع: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRestore.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                string folder = BackupManager.GetBackupFolder();
                
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                System.Diagnostics.Process.Start("explorer.exe", folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح المجلد: {ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBackupInfo();
            LoadBackupList();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F5:
                    btnRefresh_Click(null, null);
                    return true;
                case Keys.Escape:
                    this.Close();
                    return true;
                case Keys.Control | Keys.B:
                    btnCreateBackup_Click(null, null);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void UpdateHotkeyLabels()
        {
            try
            {
                if (btnRefresh != null && btnRefresh.Text != null && !btnRefresh.Text.Contains("(F5)")) btnRefresh.Text += " (F5)";
                if (btnCreateBackup != null && btnCreateBackup.Text != null && !btnCreateBackup.Text.Contains("(Ctrl+B)")) btnCreateBackup.Text += " (Ctrl+B)";
                if (btnClose != null && btnClose.Text != null && !btnClose.Text.Contains("(Esc)")) btnClose.Text += " (Esc)";
            }
            catch { }
        }

        private void lblBackupCount_Click(object sender, EventArgs e)
        {

        }
    }
}
