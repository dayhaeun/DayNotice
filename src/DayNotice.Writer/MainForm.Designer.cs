namespace DayNotice.Writer
{
    // 화면 배치 코드. Visual Studio 디자이너가 자동으로 쓰는 파일이므로 직접 고치지 않는다.
    partial class MainForm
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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Name = "MainForm";
            this.Text = "공지 작성툴";
            this.ResumeLayout(false);
        }
    }
}
