using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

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
                string editorPath = Path.Combine(Application.StartupPath, "editor", "editor.html");
                webEditor.CoreWebView2.Navigate(editorPath);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("웹 편집기를 시작하지 못했습니다.\n" + ex.Message);
            }
            lblDate.Text = "게시일 : " + DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void webEditor_Click(object sender, EventArgs e)
        {

        }


        // 에디터 내용을 html 글자로 가져온다
        private async Task<string> GetEditorHtmlAsync()
        {
            // 쪽지 내용 정하기 : "에디터야, 쪽지 내용을 가져와!"
            string script = "tinyMCE.activeEditor.getContent();";

            // 쪽지 보내고 답장 기다리기 - await = 기다리는 자리 
            var result = await webEditor.CoreWebView2.ExecuteScriptWithResultAsync(script);

            // 답장을 글자로 꺼내기
            int is_success = 0;
            string str = "";
            result.TryGetResultAsString(out str, out is_success);

            return str;   // ④ 메시지 창 대신, 꺼낸 글자를 돌려준다
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // 1. 제목 검사 
            string title = txtTitle.Text.Trim();

            // 비어 있으면 중괄호 { } 안을 실행 
            if (title == "")
            {
                MessageBox.Show("제목을 입력해주세요.");
                txtTitle.Focus(); // 커서를 제목 칸으로 옮긴다
                return; // 여기서 메서드를 종료
            }

            // 2. 서식 읽기 : 프로그램이 있는 폴더의 template.html (서식의 정확한 주소)
            string templatePath = Path.Combine(Application.StartupPath, "template.html");

            if (!File.Exists(templatePath)) // 파일이 없으면 
            {
                MessageBox.Show("서식 파일을 찾을 수 없습니다.\n" + templatePath);
                return;
            }

            // 3. 에디터 본문 가져오기 
            string bodyHtml = await GetEditorHtmlAsync();
            if (bodyHtml == "")
            {
                MessageBox.Show("본문을 입력해주세요.");
                webEditor.Focus(); // 커서를 에디터로 옮긴다
                return; // 여기서 메서드를 종료
            }
            // 4. 공지 정보 상자 채우기
            DateTime today = DateTime.Today;
            NoticeData data = new NoticeData();
            data.Title = title;
            data.PostDate = today.ToString("yyyy-MM-dd");
            data.HtmlFile = MakeFileName(today, title);

            // 5. 저장 폴더 만들기 
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string folder = Path.Combine(desktop, "공지출력", today.ToString("yyyy"));
            Directory.CreateDirectory(folder); // 폴더가 없으면 만든다. 

            // 6. html 저장 경로 + 덮어쓰기 확인 
            string htmlPath = Path.Combine(folder, data.HtmlFile);

            if (File.Exists(htmlPath))
            {
                DialogResult answer = XtraMessageBox.Show("같은 이름의 파일이 이미 있습니다. 덮어쓸까요?\n" + htmlPath, "확인",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return; // 아니요면 저장하지 않고 종료 
                }
            }
            SaveHtml(templatePath, data, bodyHtml, htmlPath);

            // 7. json 저장
            string jsonPath = Path.ChangeExtension(htmlPath, ".json");
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(jsonPath, json, new UTF8Encoding(false));

            // 8. 완료메시지 + 파일 열기 
            MessageBox.Show("저장했습니다.\n" + htmlPath + "\n" + jsonPath);
            Process.Start(htmlPath);
        }

        // 서식에 값을 채워 html 파일로 저장
        private void SaveHtml(string templatePath, NoticeData data, string bodyHtml, string htmlPath)
        {
            // 파일 전체를 UTF-8 방식으로 읽어서 글자 덩어리 하나로 가져욤 
            string html = File.ReadAllText(templatePath, Encoding.UTF8);

            // 빈칸 채우기 
            // {{제목}} 채우기
            html = html.Replace("{{제목}}", WebUtility.HtmlEncode(data.Title));

            // {{게시일}} 채우기
            html = html.Replace("{{게시일}}", data.PostDate);

            // {{본문}} 채우기
            html = html.Replace("{{본문}}", bodyHtml);

            // {{첨부목록}} 지우기 (첨부 기능 나중에)
            html = html.Replace("{{첨부목록}}", "");

            File.WriteAllText(htmlPath, html, new UTF8Encoding(true));

        }
        // <,> 같은 기호를 안전한 모양으로 바꾸고, 줄바꿈을 <br>로 넣는다. 
        private string TextToHtml(string text)
        {
            string safe = WebUtility.HtmlEncode(text);
            return safe.Replace("\r\n", "<br>").Replace("\n", "<br>");
        }

        // 파일 이름 만들기 : 261209_제목.html
        private string MakeFileName(DateTime date, string title)
        {
            string name = title;
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            name = name.Replace(' ', '_');
            return date.ToString("yyMMdd") + "_" + name + ".html";

        }
    }
}
    