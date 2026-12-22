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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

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

        private async void btnGetHtml_Click(object sender, EventArgs e) // async = 이 메서드 안에는 기다리는 일이 있다는 표시
        {
            // 쪽지 내용 정하기 : "에디터야, 쪽지 내용을 가져와!"
            string script = "tinyMCE.activeEditor.getContent();";

            // 쪽지 보내고 답장 기다리기 - await = 기다리는 자리 
            var result = await webEditor.CoreWebView2.ExecuteScriptWithResultAsync(script);

            // 답장을 글자로 꺼내기
            int is_success = 0;
            string str = "";
            result.TryGetResultAsString(out str, out is_success);

            // 메시지 창에 띄우기 
            MessageBox.Show(str);
            /*MessageBox.Show(result.ResultAsJson);*/
        }
    }
}
