using System;
using DayNotice.Core;
using Xunit;

namespace DayNotice.Core.Tests
{
    // 테스트 하나 = "이 입력을 넣으면 이 결과가 나와야 한다"는 약속 하나.
    // [Fact]가 붙은 메서드를 테스트 도구가 찾아서 자동으로 실행한다.
    public class NoticeFileNamesTests
    {
        [Fact]
        public void 기획서_예시와_같은_이름을_만든다()
        {
            string result = NoticeFileNames.MakeHtmlFileName("20261116", "11월 약가 변경 안내");

            Assert.Equal("261116_11월_약가_변경_안내.html", result);
        }

        [Fact]
        public void 제목_앞뒤_공백은_버린다()
        {
            string result = NoticeFileNames.MakeHtmlFileName("20261116", "  연말 재고 조사 안내 ");

            Assert.Equal("261116_연말_재고_조사_안내.html", result);
        }

        [Theory]
        [InlineData("2026111")]    // 7자리
        [InlineData("2026-11-16")] // 기호 포함
        [InlineData("")]
        public void 날짜가_틀리면_거부한다(string badDate)
        {
            Assert.Throws<ArgumentException>(() => NoticeFileNames.MakeHtmlFileName(badDate, "제목"));
        }

        [Fact]
        public void 제목이_비어_있으면_거부한다()
        {
            Assert.Throws<ArgumentException>(() => NoticeFileNames.MakeHtmlFileName("20261116", "   "));
        }

        [Fact]
        public void 일련번호가_음수면_삭제된_공지다()
        {
            var notice = new NoticeEntry { Date = "20261116", Seq = -1 };

            Assert.True(notice.IsDeleted);
        }
    }
}
