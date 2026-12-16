namespace NoticeMaker
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblGuide = new System.Windows.Forms.Label();
            this.lblBody = new System.Windows.Forms.Label();
            this.lblFiles = new System.Windows.Forms.Label();
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.btnAddFile = new System.Windows.Forms.Button();
            this.btnRemoveFile = new System.Windows.Forms.Button();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.txtDate = new DevExpress.XtraEditors.TextEdit();
            this.txtTitle = new DevExpress.XtraEditors.TextEdit();
            this.cboGuideColor = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtGuide = new DevExpress.XtraEditors.MemoEdit();
            this.txtBody = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTitle.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboGuideColor.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGuide.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBody.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(39, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "제목";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 70);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(69, 20);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "작성일자";
            // 
            // lblGuide
            // 
            this.lblGuide.AutoSize = true;
            this.lblGuide.Location = new System.Drawing.Point(12, 125);
            this.lblGuide.Name = "lblGuide";
            this.lblGuide.Size = new System.Drawing.Size(74, 20);
            this.lblGuide.TabIndex = 3;
            this.lblGuide.Text = "안내 문구";
            // 
            // lblBody
            // 
            this.lblBody.AutoSize = true;
            this.lblBody.Location = new System.Drawing.Point(12, 215);
            this.lblBody.Name = "lblBody";
            this.lblBody.Size = new System.Drawing.Size(39, 20);
            this.lblBody.TabIndex = 4;
            this.lblBody.Text = "본문";
            // 
            // lblFiles
            // 
            this.lblFiles.AutoSize = true;
            this.lblFiles.Location = new System.Drawing.Point(12, 505);
            this.lblFiles.Name = "lblFiles";
            this.lblFiles.Size = new System.Drawing.Size(69, 20);
            this.lblFiles.TabIndex = 5;
            this.lblFiles.Text = "첨부파일";
            // 
            // lstFiles
            // 
            this.lstFiles.ItemHeight = 20;
            this.lstFiles.Location = new System.Drawing.Point(12, 525);
            this.lstFiles.Name = "lstFiles";
            this.lstFiles.Size = new System.Drawing.Size(480, 64);
            this.lstFiles.TabIndex = 4;
            // 
            // btnAddFile
            // 
            this.btnAddFile.Location = new System.Drawing.Point(12, 603);
            this.btnAddFile.Name = "btnAddFile";
            this.btnAddFile.Size = new System.Drawing.Size(100, 28);
            this.btnAddFile.TabIndex = 5;
            this.btnAddFile.Text = "파일 추가";
            // 
            // btnRemoveFile
            // 
            this.btnRemoveFile.Location = new System.Drawing.Point(118, 603);
            this.btnRemoveFile.Name = "btnRemoveFile";
            this.btnRemoveFile.Size = new System.Drawing.Size(100, 28);
            this.btnRemoveFile.TabIndex = 6;
            this.btnRemoveFile.Text = "선택 삭제";
            // 
            // btnSave
            // 
            this.btnSave.Appearance.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Appearance.Options.UseFont = true;
            this.btnSave.Location = new System.Drawing.Point(12, 648);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(480, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "저장";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtDate
            // 
            this.txtDate.Location = new System.Drawing.Point(12, 93);
            this.txtDate.Name = "txtDate";
            this.txtDate.Properties.ReadOnly = true;
            this.txtDate.Size = new System.Drawing.Size(150, 24);
            this.txtDate.TabIndex = 8;
            this.txtDate.TabStop = false;
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(12, 38);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(480, 24);
            this.txtTitle.TabIndex = 0;
            // 
            // cboGuideColor
            // 
            this.cboGuideColor.Location = new System.Drawing.Point(392, 121);
            this.cboGuideColor.Name = "cboGuideColor";
            this.cboGuideColor.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboGuideColor.Properties.Items.AddRange(new object[] {
            "파랑",
            "빨강",
            "검정"});
            this.cboGuideColor.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboGuideColor.Size = new System.Drawing.Size(100, 24);
            this.cboGuideColor.TabIndex = 9;
            // 
            // txtGuide
            // 
            this.txtGuide.Location = new System.Drawing.Point(12, 148);
            this.txtGuide.Name = "txtGuide";
            this.txtGuide.Size = new System.Drawing.Size(480, 64);
            this.txtGuide.TabIndex = 10;
            // 
            // txtBody
            // 
            this.txtBody.Location = new System.Drawing.Point(12, 238);
            this.txtBody.Name = "txtBody";
            this.txtBody.Size = new System.Drawing.Size(480, 260);
            this.txtBody.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 700);
            this.Controls.Add(this.txtBody);
            this.Controls.Add(this.txtGuide);
            this.Controls.Add(this.cboGuideColor);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblGuide);
            this.Controls.Add(this.lblBody);
            this.Controls.Add(this.lblFiles);
            this.Controls.Add(this.lstFiles);
            this.Controls.Add(this.btnAddFile);
            this.Controls.Add(this.btnRemoveFile);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Name = "Form1";
            this.Text = "새 공지 작성";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTitle.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboGuideColor.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGuide.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBody.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblGuide;
        private System.Windows.Forms.Label lblBody;
        private System.Windows.Forms.Label lblFiles;
        private System.Windows.Forms.ListBox lstFiles;
        private System.Windows.Forms.Button btnAddFile;
        private System.Windows.Forms.Button btnRemoveFile;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.TextEdit txtDate;
        private DevExpress.XtraEditors.TextEdit txtTitle;
        private DevExpress.XtraEditors.ComboBoxEdit cboGuideColor;
        private DevExpress.XtraEditors.MemoEdit txtGuide;
        private DevExpress.XtraEditors.MemoEdit txtBody;
    }
}