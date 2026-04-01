using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using FirebirdSql.Data.FirebirdClient;
using System.Windows.Forms;
using InventaPro.DAL;
using InventaPro.BLL;
using InventaPro.Helpers;

namespace InventaPro.Forms
{
    public partial class UsersManagementForm : Form
    {
        private int? selectedUserID = null;
        private UserBLL userBLL = new UserBLL();

        public UsersManagementForm()
        {
            InitializeComponent();
        }


       

        private void UsersManagementForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadRoles();
            ClearForm();
            FormSmartHelper.SetTabOrderRightToLeft(this);
        }

        private void LoadUsers(string searchText = "", int? roleId = null, bool? isActive = null)
        {
            try
            {
                string query = @"
                    SELECT 
                        U.USERID,
                        U.USERNAME,
                        U.FULLNAME,
                        U.EMAIL,
                        U.PHONE,
                        LIST(R.ROLENAME, ', ') AS RoleName,
                        CASE WHEN U.ISACTIVE = 1 THEN 'نشط' ELSE 'غير نشط' END AS Status,
                        U.LASTLOGIN,
                        U.CREATEDAT
                    FROM USERS U
                    LEFT JOIN USERROLES UR ON U.USERID = UR.USERID
                    LEFT JOIN ROLES R ON UR.ROLEID = R.ROLEID";

                var conditions = new List<string>();
                var parameters = new List<FbParameter>();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    conditions.Add("(U.USERNAME LIKE @Search OR U.FULLNAME LIKE @Search OR U.EMAIL LIKE @Search)");
                    parameters.Add(new FbParameter("@Search", "%" + searchText + "%"));
                }

                if (roleId.HasValue && roleId.Value > 0)
                {
                    conditions.Add("EXISTS (SELECT 1 FROM USERROLES UR WHERE UR.USERID = U.USERID AND UR.ROLEID = @RoleID)");
                    parameters.Add(new FbParameter("@RoleID", roleId.Value));
                }

                if (isActive.HasValue)
                {
                    conditions.Add("U.ISACTIVE = @IsActive");
                    parameters.Add(new FbParameter("@IsActive", isActive.Value ? 1 : 0));
                }

                query += " WHERE 1=1 AND COALESCE(U.ISSYSTEM, 0) = 0";
                if (conditions.Count > 0)
                {
                    query += " AND " + string.Join(" AND ", conditions);
                }

                query += @"
                    GROUP BY U.USERID, U.USERNAME, U.FULLNAME, U.EMAIL, U.PHONE, U.ISACTIVE, U.LASTLOGIN, U.CREATEDAT
                    ORDER BY U.CREATEDAT DESC";

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddRange(parameters.ToArray());
                    var adapter = new FbDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt;
                }

                // تنسيق الأعمدة
                if (dgvUsers.Columns.Count > 0)
                {
                    GridHelper.ApplyStyle(dgvUsers);
                    GridHelper.SetColumn(dgvUsers, "UserID",    "م",                    50);
                    GridHelper.SetColumn(dgvUsers, "Username",  "اسم المستخدم",        130);
                    GridHelper.SetColumn(dgvUsers, "FullName",  "الاسم الكامل",        160);
                    GridHelper.SetColumn(dgvUsers, "Email",     "البريد الإلكتروني",   180);
                    GridHelper.SetColumn(dgvUsers, "Phone",     "الهاتف",               110);
                    GridHelper.SetColumn(dgvUsers, "RoleName",  "الدور",               100, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvUsers, "Status",    "الحالة",               80, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvUsers, "LastLogin", "آخر دخول",            120, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.SetColumn(dgvUsers, "CreatedAt", "تاريخ الإنشاء",       120, align: DataGridViewContentAlignment.MiddleCenter);
                    GridHelper.ApplyDateFormat(dgvUsers, "LastLogin", "CreatedAt");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل المستخدمين: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRoles()
        {
            try
            {
                string query = "SELECT RoleID, RoleName FROM Roles WHERE IsActive = 1";
                
                using (var conn = DatabaseConnection.GetConnection())
                {
                    var adapter = new FbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    
                    cmbRole.DataSource = dt;
                    cmbRole.DisplayMember = "RoleName";
                    cmbRole.ValueMember = "RoleID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الأدوار: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            if (selectedUserID == null)
                            {
                                // إضافة مستخدم جديد (استخدام RETURNING للحصول على المعرف في Firebird)
                                string insertUserQuery = @"
                                    INSERT INTO USERS (USERNAME, PASSWORDHASH, FULLNAME, EMAIL, ISACTIVE)
                                    VALUES (@Username, @PasswordHash, @FullName, @Email, @IsActive)
                                    RETURNING USERID";

                                int newUserID;
                                using (var cmd = new FbCommand(insertUserQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                                    cmd.Parameters.AddWithValue("@PasswordHash", userBLL.HashPassword(txtPassword.Text));
                                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());
                                    cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);

                                    newUserID = Convert.ToInt32(cmd.ExecuteScalar());
                                }

                                // ربط المستخدم بالدور
                                string insertUserRoleQuery = @"
                                    INSERT INTO UserRoles (UserID, RoleID)
                                    VALUES (@UserID, @RoleID)";

                                using (var cmd = new FbCommand(insertUserRoleQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", newUserID);
                                    cmd.Parameters.AddWithValue("@RoleID", cmbRole.SelectedValue);
                                    cmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                MessageBox.Show("تم إضافة المستخدم بنجاح", "نجح", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                // تعديل مستخدم موجود
                                string updateUserQuery = @"
                                    UPDATE USERS 
                                    SET FULLNAME = @FullName,
                                        EMAIL = @Email,
                                        ISACTIVE = @IsActive
                                    WHERE USERID = @UserID";

                                using (var cmd = new FbCommand(updateUserQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", selectedUserID);
                                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim());
                                    cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked ? 1 : 0);

                                    cmd.ExecuteNonQuery();
                                }

                                // تحديث الدور
                                string deleteOldRolesQuery = "DELETE FROM USERROLES WHERE USERID = @UserID";
                                using (var cmd = new FbCommand(deleteOldRolesQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", selectedUserID);
                                    cmd.ExecuteNonQuery();
                                }

                                string insertNewRoleQuery = @"
                                    INSERT INTO USERROLES (USERID, ROLEID)
                                    VALUES (@UserID, @RoleID)";
                                using (var cmd = new FbCommand(insertNewRoleQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@UserID", selectedUserID);
                                    cmd.Parameters.AddWithValue("@RoleID", cmbRole.SelectedValue);
                                    cmd.ExecuteNonQuery();
                                }

                                // تحديث كلمة المرور إذا تم إدخالها
                                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                                {
                                    string updatePasswordQuery = @"
                                        UPDATE USERS 
                                        SET PASSWORDHASH = @PasswordHash 
                                        WHERE USERID = @UserID";

                                    using (var cmd = new FbCommand(updatePasswordQuery, conn, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@UserID", selectedUserID);
                                        cmd.Parameters.AddWithValue("@PasswordHash", userBLL.HashPassword(txtPassword.Text));
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                                transaction.Commit();
                                MessageBox.Show("تم تحديث المستخدم بنجاح", "نجح", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            LoadUsers();
                            ClearForm();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ المستخدم: {ex.Message}", "خطأ", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                selectedUserID = Convert.ToInt32(row.Cells["UserID"].Value);

                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                cmbRole.Text = row.Cells["RoleName"].Value.ToString();
                chkIsActive.Checked = row.Cells["Status"].Value.ToString() == "نشط";

                txtUsername.Enabled = false;
                txtPassword.Text = "";
                lblPasswordNote.Visible = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserID == null)
            {
                MessageBox.Show("الرجاء اختيار مستخدم للحذف", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedUserID == SessionManager.CurrentUser.UserID)
            {
                MessageBox.Show("لا يمكنك حذف حسابك الخاص", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف هذا المستخدم؟\nهذا الإجراء لا يمكن التراجع عنه.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        // منع حذف المستخدمين النظاميين
                        string query = "DELETE FROM USERS WHERE USERID = @UserID AND COALESCE(ISSYSTEM, 0) = 0";
                        
                        using (var cmd = new FbCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserID", selectedUserID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("تم حذف المستخدم بنجاح", "نجح", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في حذف المستخدم: {ex.Message}", "خطأ", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            selectedUserID = null;
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            chkIsActive.Checked = true;
            txtUsername.Enabled = true;
            lblPasswordNote.Visible = false;
            
            if (cmbRole.Items.Count > 0)
                cmbRole.SelectedIndex = 0;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (selectedUserID == null && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("الرجاء إدخال كلمة المرور", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // التحقق من قوة كلمة المرور عند إدخالها (مستخدم جديد أو تعديل)
            if (!string.IsNullOrWhiteSpace(txtPassword.Text) && !userBLL.ValidatePassword(txtPassword.Text))
            {
                MessageBox.Show("كلمة المرور يجب ألا تقل عن 6 أحرف.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("الرجاء إدخال الاسم الكامل", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("الرجاء اختيار الدور", "تنبيه", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            return true;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2:
                    btnNew_Click(null, null);
                    return true;
                case Keys.F9:
                    btnSave_Click(null, null);
                    return true;
                
                case Keys.Escape:
                    this.Close();
                    return true;
                case Keys.Control | Keys.S:
                    btnSave_Click(null, null);
                    return true;
                case Keys.Control | Keys.N:
                    btnNew_Click(null, null);
                    return true;
                case Keys.F5:
                    LoadUsers();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        
        private void WireSelectAll(Control root)
        {
            foreach (Control c in root.Controls)
            {
                c.Enter -= SelectAllOnEnterLocal;
                c.Enter += SelectAllOnEnterLocal;
                if (c.HasChildren) WireSelectAll(c);
            }
        }

        private void SelectAllOnEnterLocal(object sender, EventArgs e)
        {
            if (sender is TextBoxBase tb) tb.SelectAll();
            else if (sender is ComboBox cb)
            {
                if (cb.DropDownStyle == ComboBoxStyle.DropDown) cb.SelectAll(); else cb.DroppedDown = true;
            }
            else if (sender is NumericUpDown nud) nud.Select(0, nud.Text.Length);
            else if (sender is MaskedTextBox mtb) mtb.SelectAll();
        }

        private void UpdateHotkeyLabels()
        {
            if (btnNew != null && btnNew.Text != null && !btnNew.Text.Contains("(F2)")) btnNew.Text += " (F2)";
            if (btnSave != null && btnSave.Text != null && !btnSave.Text.Contains("(F9)")) btnSave.Text += " (F9)";
        }
    }
}
