using System;

namespace DayNotice.Core
{
    /// <summary>
    /// 기획서 3장 "파일 이름 규칙"을 코드로 옮긴 곳.
    /// 규칙이 바뀌면 이 파일만 고치면 작성툴과 뷰어에 모두 반영된다.
    /// </summary>
    public static class NoticeFileNames
    {
        /// <summary>
        /// 공지 html 파일 이름을 만든다.
        /// 규칙: YYMMDD_제목.html, 제목의 공백은 _ 로 바꾼다.
        /// 예: ("20261116", "11월 약가 변경 안내") → "261116_11월_약가_변경_안내.html"
        /// </summary>
        public static string MakeHtmlFileName(string date, string title)
        {
            CheckDate(date);
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("제목이 비어 있습니다.", nameof(title));

            string yymmdd = date.Substring(2);                 // "20261116" → "261116"
            string safeTitle = title.Trim().Replace(" ", "_"); // 앞뒤 공백 제거, 가운데 공백은 _
            return yymmdd + "_" + safeTitle + ".html";
        }

        /// <summary>
        /// 날짜가 숫자 8자리인지 검사한다. 틀리면 예외(오류)를 던져 잘못된 파일 이름이 서버에 올라가지 않게 막는다.
        /// </summary>
        private static void CheckDate(string date)
        {
            if (date == null || date.Length != 8)
                throw new ArgumentException("날짜는 8자리여야 합니다. 예: 20261116", nameof(date));

            foreach (char c in date)
            {
                if (c < '0' || c > '9')
                    throw new ArgumentException("날짜는 숫자만 쓸 수 있습니다. 예: 20261116", nameof(date));
            }
        }
    }
}
