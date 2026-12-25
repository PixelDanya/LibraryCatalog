namespace LibraryCatalog.Forms
{
    partial class ReaderMenuForm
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
            this.btnOpenBooks = new System.Windows.Forms.Button();
            this.btnOpenDebts = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.picHint = new System.Windows.Forms.PictureBox();
            this.tmrAnimation = new System.Windows.Forms.Timer();
            this.rtfDoc = new System.Windows.Forms.RichTextBox();
            this.btnHelp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picHint)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 60, 110);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(520, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Меню читателя";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblUser.Location = new System.Drawing.Point(20, 60);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(480, 25);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Пользователь:";
            // 
            // btnOpenBooks
            // 
            this.btnOpenBooks.BackColor = System.Drawing.Color.FromArgb(30, 100, 180);
            this.btnOpenBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenBooks.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnOpenBooks.ForeColor = System.Drawing.Color.White;
            this.btnOpenBooks.Location = new System.Drawing.Point(80, 110);
            this.btnOpenBooks.Name = "btnOpenBooks";
            this.btnOpenBooks.Size = new System.Drawing.Size(360, 60);
            this.btnOpenBooks.TabIndex = 2;
            this.btnOpenBooks.Text = "Каталог книг";
            this.btnOpenBooks.UseVisualStyleBackColor = false;
            // 
            // btnOpenDebts
            // 
            this.btnOpenDebts.BackColor = System.Drawing.Color.FromArgb(180, 100, 30);
            this.btnOpenDebts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenDebts.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnOpenDebts.ForeColor = System.Drawing.Color.White;
            this.btnOpenDebts.Location = new System.Drawing.Point(80, 190);
            this.btnOpenDebts.Name = "btnOpenDebts";
            this.btnOpenDebts.Size = new System.Drawing.Size(360, 60);
            this.btnOpenDebts.TabIndex = 3;
            this.btnOpenDebts.Text = "Мои брони и задолженности";
            this.btnOpenDebts.UseVisualStyleBackColor = false;
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(100, 100, 160);
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Location = new System.Drawing.Point(80, 270);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(170, 50);
            this.btnHelp.TabIndex = 4;
            this.btnHelp.Text = "Справка (F1)";
            this.btnHelp.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(160, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(270, 270);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(170, 50);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Выход (Esc)";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Location = new System.Drawing.Point(20, 340);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(480, 25);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picHint
            // 
            this.picHint.Location = new System.Drawing.Point(200, 370);
            this.picHint.Name = "picHint";
            this.picHint.Size = new System.Drawing.Size(120, 50);
            this.picHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHint.TabIndex = 7;
            this.picHint.TabStop = false;
            // 
            // rtfDoc
            // 
            this.rtfDoc.Location = new System.Drawing.Point(20, 60);
            this.rtfDoc.Name = "rtfDoc";
            this.rtfDoc.ReadOnly = true;
            this.rtfDoc.Size = new System.Drawing.Size(480, 360);
            this.rtfDoc.TabIndex = 8;
            this.rtfDoc.Text = "";
            this.rtfDoc.Visible = false;
            // 
            // tmrAnimation
            // 
            this.tmrAnimation.Interval = 150;
            // 
            // ReaderMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.ClientSize = new System.Drawing.Size(520, 450);
            this.Controls.Add(this.rtfDoc);
            this.Controls.Add(this.picHint);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.btnOpenDebts);
            this.Controls.Add(this.btnOpenBooks);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "ReaderMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню читателя";
            ((System.ComponentModel.ISupportInitialize)(this.picHint)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnOpenBooks;
        private System.Windows.Forms.Button btnOpenDebts;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.PictureBox picHint;
        private System.Windows.Forms.Timer tmrAnimation;
        private System.Windows.Forms.RichTextBox rtfDoc;
    }
}