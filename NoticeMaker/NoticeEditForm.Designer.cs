namespace NoticeMaker
{
    partial class NoticeEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.webEditor = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.btnGetHtml = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.webEditor)).BeginInit();
            this.SuspendLayout();
            // 
            // webEditor
            // 
            this.webEditor.AllowExternalDrop = true;
            this.webEditor.CreationProperties = null;
            this.webEditor.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webEditor.Location = new System.Drawing.Point(0, 0);
            this.webEditor.Name = "webEditor";
            this.webEditor.Size = new System.Drawing.Size(1198, 753);
            this.webEditor.TabIndex = 0;
            this.webEditor.ZoomFactor = 1D;
            this.webEditor.Click += new System.EventHandler(this.webEditor_Click);
            // 
            // btnGetHtml
            // 
            this.btnGetHtml.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGetHtml.Location = new System.Drawing.Point(0, 0);
            this.btnGetHtml.Name = "btnGetHtml";
            this.btnGetHtml.Size = new System.Drawing.Size(1198, 34);
            this.btnGetHtml.TabIndex = 1;
            this.btnGetHtml.Text = "내용 확인";
            this.btnGetHtml.Click += new System.EventHandler(this.btnGetHtml_Click);
            // 
            // NoticeEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1198, 753);
            this.Controls.Add(this.btnGetHtml);
            this.Controls.Add(this.webEditor);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "NoticeEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "새 공지 작성";
            this.Load += new System.EventHandler(this.NoticeEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.webEditor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webEditor;
        private DevExpress.XtraEditors.SimpleButton btnGetHtml;
    }
}