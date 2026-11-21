using System;
using System.Windows.Forms;

namespace DayNotice.Viewer
{
    static class Program
    {
        // 시작점. 프로그램을 더블클릭하면 여기부터 실행된다.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 첫 화면을 띄우고, 사용자가 창을 닫을 때까지 여기서 이벤트를 기다린다.
            Application.Run(new MainForm());
        }
    }
}
