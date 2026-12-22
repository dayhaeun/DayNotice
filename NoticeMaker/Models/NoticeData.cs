using System.Collections.Generic;

namespace NoticeMaker
{
    // 공지 한 건의 정보. 이 내용이 json으로 저장된다 (본문은 html 파일 쪽)
    public class NoticeData
    {
        public string Title { get; set; }          // 제목
        public string PostDate { get; set; }       // 게시일 (yyyy-MM-dd)
        public string HtmlFile { get; set; }       // 짝이 되는 html 파일 이름
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();  // 첨부 목록 (오늘은 비어 있음)
    }

    // 첨부 파일 하나의 정보
    public class Attachment
    {
        public string SavedName { get; set; }      // files 폴더에 저장된 이름
        public string DisplayName { get; set; }    // 공지에 보일 이름
    }
}