namespace LibraryCatalog.Forms
{
    partial class LibrarianMenuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnOpenRequests = new System.Windows.Forms.Button();
            this.btnOpenDebts = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 60, 110);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(480, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Меню библиотекаря";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblUser.Location = new System.Drawing.Point(20, 60);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(440, 25);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Пользователь:";
            // 
            // btnOpenRequests
            // 
            this.btnOpenRequests.BackColor = System.Drawing.Color.FromArgb(30, 100, 180);
            this.btnOpenRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenRequests.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnOpenRequests.ForeColor = System.Drawing.Color.White;
            this.btnOpenRequests.Location = new System.Drawing.Point(60, 110);
            this.btnOpenRequests.Name = "btnOpenRequests";
            this.btnOpenRequests.Size = new System.Drawing.Size(360, 60);
            this.btnOpenRequests.TabIndex = 2;
            this.btnOpenRequests.Text = "Заявки на бронирование";
            this.btnOpenRequests.UseVisualStyleBackColor = false;
            // 
            // btnOpenDebts
            // 
            this.btnOpenDebts.BackColor = System.Drawing.Color.FromArgb(180, 100, 30);
            this.btnOpenDebts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenDebts.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnOpenDebts.ForeColor = System.Drawing.Color.White;
            this.btnOpenDebts.Location = new System.Drawing.Point(60, 190);
            this.btnOpenDebts.Name = "btnOpenDebts";
            this.btnOpenDebts.Size = new System.Drawing.Size(360, 60);
            this.btnOpenDebts.TabIndex = 3;
            this.btnOpenDebts.Text = "Брони и задолженности";
            this.btnOpenDebts.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(160, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(150, 280);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 50);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Выход (Esc)";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Location = new System.Drawing.Point(20, 350);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(440, 25);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LibrarianMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.ClientSize = new System.Drawing.Size(480, 400);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnOpenDebts);
            this.Controls.Add(this.btnOpenRequests);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "LibrarianMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню библиотекаря";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnOpenRequests;
        private System.Windows.Forms.Button btnOpenDebts;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblStatus;
    }
}