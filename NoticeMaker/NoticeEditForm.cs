using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NoticeMaker
{
    public partial class NoticeEditForm : DevExpress.XtraEditors.XtraForm
    {
        public NoticeEditForm()
        {
            InitializeComponent();
        }

        private async void NoticeEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                await webEditor.EnsureCoreWebView2Async(); // 웹뷰2 준비
                webEditor.NavigateToString("<h1>안녕하세요</h1>");
                string editorPath = Path.Combine(Application.StartupPath, "editor", "editor.html");
                webEditor.CoreWebView2.Navigate(editorPath);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("웹 편집기를 시작하지 못했습니다.\n" + ex.Message);
            }
        }

        private void webEditor_Click(object sender, EventArgs e)
        {

        }
    }
}
