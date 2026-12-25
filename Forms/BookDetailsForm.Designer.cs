namespace LibraryCatalog.Forms
{
    partial class BookDetailsForm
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
            this.lblBookTitle = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.rtfAnnotation = new System.Windows.Forms.RichTextBox();
            this.btnSendRequest = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnShowAnnotation = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 60, 110);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Карточка книги";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBookTitle
            // 
            this.lblBookTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBookTitle.Location = new System.Drawing.Point(20, 50);
            this.lblBookTitle.Name = "lblBookTitle";
            this.lblBookTitle.Size = new System.Drawing.Size(520, 30);
            this.lblBookTitle.TabIndex = 1;
            this.lblBookTitle.Text = "Название";
            // 
            // lblAuthor
            // 
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAuthor.Location = new System.Drawing.Point(20, 85);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(520, 25);
            this.lblAuthor.TabIndex = 2;
            this.lblAuthor.Text = "Автор:";
            // 
            // lblAvailable
            // 
            this.lblAvailable.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAvailable.Location = new System.Drawing.Point(20, 115);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(520, 25);
            this.lblAvailable.TabIndex = 3;
            this.lblAvailable.Text = "Доступность:";
            // 
            // rtfAnnotation
            // 
            this.rtfAnnotation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtfAnnotation.Location = new System.Drawing.Point(20, 150);
            this.rtfAnnotation.Name = "rtfAnnotation";
            this.rtfAnnotation.ReadOnly = true;
            this.rtfAnnotation.Size = new System.Drawing.Size(520, 200);
            this.rtfAnnotation.TabIndex = 4;
            this.rtfAnnotation.Text = "";
            // 
            // btnSendRequest
            // 
            this.btnSendRequest.BackColor = System.Drawing.Color.FromArgb(60, 140, 80);
            this.btnSendRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendRequest.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSendRequest.ForeColor = System.Drawing.Color.White;
            this.btnSendRequest.Location = new System.Drawing.Point(20, 370);
            this.btnSendRequest.Name = "btnSendRequest";
            this.btnSendRequest.Size = new System.Drawing.Size(200, 50);
            this.btnSendRequest.TabIndex = 5;
            this.btnSendRequest.Text = "Забронировать";
            this.btnSendRequest.UseVisualStyleBackColor = false;
            // 
            // btnShowAnnotation
            // 
            this.btnShowAnnotation.BackColor = System.Drawing.Color.FromArgb(100, 100, 160);
            this.btnShowAnnotation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAnnotation.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnShowAnnotation.ForeColor = System.Drawing.Color.White;
            this.btnShowAnnotation.Location = new System.Drawing.Point(240, 370);
            this.btnShowAnnotation.Name = "btnShowAnnotation";
            this.btnShowAnnotation.Size = new System.Drawing.Size(150, 50);
            this.btnShowAnnotation.TabIndex = 6;
            this.btnShowAnnotation.Text = "Аннотация (F1)";
            this.btnShowAnnotation.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(100, 100, 120);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(410, 370);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 50);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Назад (Esc)";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Location = new System.Drawing.Point(20, 430);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(520, 25);
            this.lblStatus.TabIndex = 8;
            // 
            // BookDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.ClientSize = new System.Drawing.Size(560, 470);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnShowAnnotation);
            this.Controls.Add(this.btnSendRequest);
            this.Controls.Add(this.rtfAnnotation);
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.lblBookTitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "BookDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Карточка книги";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBookTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.RichTextBox rtfAnnotation;
        private System.Windows.Forms.Button btnSendRequest;
        private System.Windows.Forms.Button btnShowAnnotation;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblStatus;
    }
}