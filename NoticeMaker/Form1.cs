using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics; // Process (브라우저로 열기) 
using System.IO;
using System.Net; // WebUtility (글자 안전 처리)
using DevExpress.XtraEditors; 
using Newtonsoft.Json; 

namespace NoticeMaker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();   // 배치도(Designer.cs)대로 칸들을 만든다
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // 창이 열리면 채울 기본값들
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");   // 오늘 날짜
            txtGuide.Text = "※ 창을 바로 닫지 마시고, 공지사항 내용을 확인하신 뒤 약국장님께 꼭 전달 부탁드립니다!";
            cboGuideColor.SelectedIndex = 0;   // 목록의 0번째 = "파랑"
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. 제목이 비어있으면 과정을 멈추고 메시지를 띄운다. 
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
            }

            // 파일 전체를 UTF-8 방식으로 읽어서 글자 덩어리 하나로 가져욤 
            string html = File.ReadAllText(templatePath, Encoding.UTF8);

            // 3. {{제목}} 채우기
            html = html.Replace("{{제목}}", WebUtility.HtmlEncode(title));

            // 4-1. {{게시일}} 채우기
            html = html.Replace("{{게시일}}", txtDate.Text);

            // 4-2. {{첨부목록}} 지우기 (첨부 기능 나중에)
            html = html.Replace("{{첨부목록}}", "");

            // 4-3. {{안내문구색}} 채우기
            html = html.Replace("{{안내문구색}}", ToCssColor(cboGuideColor.Text));
            
            // 4-4. {{안내문구}} 채우기
            html = html.Replace("{{안내문구}}", TextToHtml(txtGuide.Text));

            // 4-5. {{본문}} 채우기
            html = html.Replace("{{본문}}", TextToHtml(txtBody.Text));

            // 4. 바탕화면에 test.html로 저장 (임시로)
            DateTime today = DateTime.Today;
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string folder = Path.Combine(desktop, "공지출력", today.ToString("yyyy"));
            Directory.CreateDirectory(folder); // 폴더가 없으면 만든다. 
            string path = Path.Combine(folder, MakeFileName(today, title));

            if (File.Exists(path))
            {
                DialogResult answer = XtraMessageBox.Show("같은 이름의 파일이 이미 있습니다. 덮어쓸까요?\n" + path, "확인",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if(answer != DialogResult.Yes)
                {
                    return; // 아니요면 저장하지 않고 종료 
                }
            }
            File.WriteAllText(path, html, new UTF8Encoding(true));

            MessageBox.Show("저장했습니다.\n" + path);
            Process.Start(path);
          
            
        }

        // 화면의 한글 색 이름을 html이 아는 영어 색 이름으로 바꾼다
        private string ToCssColor(string koreanName)
        {
            switch (koreanName)
            {
                case "빨강": return "red";
                case "검정": return "black";
                default: return "blue";
            }
        }
        // 직원이 입력한 여러 줄 글자를 html에 안전하게 넣는다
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
            foreach(char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            name = name.Replace(' ', '_');
            return date.ToString("yyMMdd") + "_" + name + ".html";

        }

    }
}
