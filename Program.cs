using DeliveryApp;
using System; // 기본 시스템 기능을 사용하기 위해 가져옵니다
using System.Collections.Generic; // 제네릭 컬렉션 기능을 사용하기 위해 가져옵니다
using System.Linq; // LINQ 쿼리 기능을 사용하기 위해 가져옵니다
using System.Threading.Tasks; // 비동기 작업 기능을 사용하기 위해 가져옵니다
using System.Windows.Forms; // 윈폼 애플리케이션 실행을 위해 가져옵니다

namespace manageDeliverySystem // 프로그램의 이름 공간을 정의합니다
{
    internal static class Program // 프로그램 시작점을 담는 내부 정적 클래스를 정의합니다
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread] // 윈폼 UI 스레드가 단일 스레드 아파트먼트(STA) 모드로 동작하도록 지정합니다
        static void Main() // 프로그램이 실행될 때 가장 먼저 호출되는 메인 메서드입니다
        {
            Application.EnableVisualStyles(); // 운영체제의 시각 스타일(테마)을 컨트롤에 적용합니다
            Application.SetCompatibleTextRenderingDefault(false); // 텍스트 렌더링 기본 옵션을 설정합니다
            Application.Run(new Form1()); // Form1 인스턴스를 생성하고 메인 윈폼 애플리케이션을 실행합니다
        }
    }
}