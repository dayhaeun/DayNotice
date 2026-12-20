using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
            await webEditor.EnsureCoreWebView2Async(); // 웹뷰2 준비
            webEditor.NavigateToString("<h1>안녕하세요</h1>");
        }

    }
}
