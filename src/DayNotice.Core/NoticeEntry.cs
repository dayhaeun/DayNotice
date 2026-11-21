namespace DayNotice.Core
{
    /// <summary>
    /// 목차 파일(DayFetchIndex, noticealllist)에 적힌 공지 한 줄을 표현하는 설계도.
    /// 예: 20261116 [탭] 1 [탭] 11월 약가 변경 안내 [공백] /2026/261116_11월_약가_변경_안내.html
    /// </summary>
    public class NoticeEntry
    {
        /// <summary>공지 날짜. 8자리 글자. 예: "20261116"</summary>
        public string Date { get; set; }

        /// <summary>일련번호. 음수(예: -1)면 약국에서 그 공지를 삭제한다.</summary>
        public int Seq { get; set; }

        /// <summary>공지 제목. 예: "11월 약가 변경 안내"</summary>
        public string Title { get; set; }

        /// <summary>DayNotice 폴더 기준 html 경로. 예: "/2026/261116_11월_약가_변경_안내.html"</summary>
        public string Path { get; set; }

        /// <summary>
        /// 삭제된 공지인지. 따로 저장하지 않고 Seq를 보고 계산한다.
        /// </summary>
        public bool IsDeleted
        {
            get { return Seq < 0; }
        }
    }
}
