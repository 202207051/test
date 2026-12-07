using System; // 기본 시스템 기능을 사용하기 위해 가져옵니다
using System.Windows.Forms; // 윈폼 컨트롤과 메시지박스를 사용하기 위해 가져옵니다
using MySql.Data.MySqlClient; // MySQL 데이터베이스 연결 및 SQL 실행을 위해 가져옵니다

namespace DeliveryApp // 택배 발송 관리 프로그램의 이름 공간을 정의합니다
{
    public partial class Form1 : Form // 메인 윈폼 화면 클래스를 정의합니다
    {
        // MySQL 서버 접속 정보를 담은 연결 문자열입니다
        string connStr = "Server=localhost;Database=DeliveryDB;Uid=root;Pwd=1234;";

        public Form1() // 폼이 생성될 때 실행되는 생성자입니다
        {
            InitializeComponent(); // 디자이너에 배치한 컨트롤들을 초기화합니다
            InitControls(); // 콤보박스와 리스트뷰 초기 설정을 수행합니다
            LoadDeliveryList(); // 프로그램 시작 시 택배 목록을 조회합니다
        }

        void InitControls() // 화면 컨트롤들의 기본 옵션을 설정하는 메서드입니다
        {
            cboDeliveryType.Items.Clear(); // 배송 종류 콤보박스 기존 항목을 지웁니다
            cboDeliveryType.Items.Add("일반택배"); // 배송 종류 항목으로 일반택배를 추가합니다
            cboDeliveryType.Items.Add("빠른택배"); // 배송 종류 항목으로 빠른택배를 추가합니다
            cboDeliveryType.Items.Add("기타"); // 배송 종류 항목으로 기타를 추가합니다
            cboDeliveryType.SelectedIndex = 0; // 배송 종류 기본 선택 항목을 첫 번째로 지정합니다

            cboStatus.Items.Clear(); // 배송 상태 콤보박스 기존 항목을 지웁니다
            cboStatus.Items.Add("접수"); // 배송 상태 항목으로 접수를 추가합니다
            cboStatus.Items.Add("배송중"); // 배송 상태 항목으로 배송중을 추가합니다
            cboStatus.Items.Add("배송완료"); // 배송 상태 항목으로 배송완료를 추가합니다
            cboStatus.SelectedIndex = 0; // 배송 상태 기본 선택 항목을 첫 번째로 지정합니다

            lvDelivery.View = View.Details; // 리스트뷰를 열과 행이 표시되는 상세 보기로 설정합니다
            lvDelivery.FullRowSelect = true; // 리스트뷰 행 클릭 시 전체 행이 선택되도록 설정합니다
            lvDelivery.GridLines = true; // 리스트뷰 항목 구분선을 표시합니다
            lvDelivery.Columns.Clear(); // 기존 리스트뷰 열을 초기화합니다
            lvDelivery.Columns.Add("ID", 50); // 레코드 식별용 ID 열을 추가합니다
            lvDelivery.Columns.Add("보내는 사람", 100); // 보내는 사람 열을 추가합니다
            lvDelivery.Columns.Add("받는 사람", 100); // 받는 사람 열을 추가합니다
            lvDelivery.Columns.Add("배송 주소", 160); // 배송 주소 열을 추가합니다
            lvDelivery.Columns.Add("배송 종류", 90); // 배송 종류 열을 추가합니다
            lvDelivery.Columns.Add("상태", 80); // 배송 상태 열을 추가합니다
            lvDelivery.Columns.Add("발송 날짜", 100); // 발송 날짜 열을 추가합니다
        }

        int CheckRequiredInputs() // 보내는 사람과 받는 사람 입력 여부를 확인하는 메서드입니다
        {
            int isInvalid = 0; // 필수 입력 누락 여부입니다 (0: 정상, 1: 누락)
            string senderText = txtSender.Text.Trim(); // 보내는 사람 입력값 앞뒤 공백을 제거합니다
            string receiverText = txtReceiver.Text.Trim(); // 받는 사람 입력값 앞뒤 공백을 제거합니다

            if (senderText == "") // 보내는 사람 값이 비어 있는지 확인합니다
            {
                isInvalid = 1; // 누락 상태를 1로 설정합니다
            }

            if (receiverText == "") // 받는 사람 값이 비어 있는지 확인합니다
            {
                isInvalid = 1; // 누락 상태를 1로 설정합니다
            }

            return isInvalid; // 검사 결과를 반환합니다
        }

        void ClearInputs() // 입력 컨트롤들을 초기 상태로 비우는 메서드입니다
        {
            txtSender.Text = ""; // 보내는 사람 입력칸을 비웁니다
            txtReceiver.Text = ""; // 받는 사람 입력칸을 비웁니다
            txtAddress.Text = ""; // 배송 주소 입력칸을 비웁니다
            cboDeliveryType.SelectedIndex = 0; // 배송 종류를 첫 번째 항목으로 되돌립니다
            cboStatus.SelectedIndex = 0; // 배송 상태를 첫 번째 항목으로 되돌립니다
            dtpSendDate.Value = DateTime.Now; // 발송 날짜를 현재 날짜로 되돌립니다
        }

        void btnInsert_Click(object sender, EventArgs e) // 등록 버튼 클릭 시 DB에 데이터를 저장합니다
        {
            int checkResult = CheckRequiredInputs(); // 필수 입력 항목 누락 여부를 확인합니다

            if (checkResult == 1) // 필수 입력 항목이 비어 있는 경우입니다
            {
                MessageBox.Show("보내는 사람과 받는 사람을 모두 입력하세요."); // 안내 메시지를 출력합니다
                return; // 등록을 중단하고 메서드를 종료합니다
            }

            MySqlConnection conn = new MySqlConnection(connStr); // DB 연결 객체를 생성합니다
            conn.Open(); // MySQL 연결을 엽니다

            string sql = "INSERT INTO Delivery (sender, receiver, address, delivery_type, status, send_date) VALUES (@sender, @receiver, @address, @delivery_type, @status, @send_date)"; // 택배 정보를 추가하는 INSERT 쿼리입니다
            MySqlCommand cmd = new MySqlCommand(sql, conn); // SQL 명령 객체를 생성합니다
            cmd.Parameters.AddWithValue("@sender", txtSender.Text.Trim()); // @sender 파라미터에 보내는 사람 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@receiver", txtReceiver.Text.Trim()); // @receiver 파라미터에 받는 사람 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim()); // @address 파라미터에 배송 주소 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@delivery_type", cboDeliveryType.Text); // @delivery_type 파라미터에 배송 종류 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@status", cboStatus.Text); // @status 파라미터에 배송 상태 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@send_date", dtpSendDate.Value.ToString("yyyy-MM-dd")); // @send_date 파라미터에 발송 날짜 값을 바인딩합니다

            cmd.ExecuteNonQuery(); // INSERT 쿼리를 실행해 DB에 저장합니다
            conn.Close(); // DB 연결을 닫습니다

            MessageBox.Show("택배 정보가 등록되었습니다."); // 등록 완료 메시지를 출력합니다
            ClearInputs(); // 입력칸을 초기화합니다
            LoadDeliveryList(); // 등록된 내용을 반영해 목록을 새로 불러옵니다
        }

        void btnLoad_Click(object sender, EventArgs e) // 전체조회 버튼 클릭 시 목록을 조회합니다
        {
            LoadDeliveryList(); // 전체 택배 목록 조회 메서드를 호출합니다
        }

        void LoadDeliveryList() // DB에서 전체 택배 데이터를 조회해 ListView에 표시합니다
        {
            lvDelivery.Items.Clear(); // 기존 ListView 항목을 모두 지웁니다

            MySqlConnection conn = new MySqlConnection(connStr); // DB 연결 객체를 생성합니다
            conn.Open(); // MySQL 연결을 엽니다

            string sql = "SELECT id, sender, receiver, address, delivery_type, status, send_date FROM Delivery ORDER BY id DESC"; // 전체 택배 목록을 조회하는 SELECT 쿼리입니다
            MySqlCommand cmd = new MySqlCommand(sql, conn); // SQL 명령 객체를 생성합니다
            MySqlDataReader reader = cmd.ExecuteReader(); // 조회 결과를 읽기 위한 리더 객체를 가져옵니다

            while (reader.Read()) // 읽어올 레코드가 있는 동안 반복합니다
            {
                ListViewItem item = new ListViewItem(reader["id"].ToString()); // 첫 번째 열(ID)로 ListViewItem을 생성합니다
                item.SubItems.Add(reader["sender"].ToString()); // 보내는 사람 값을 하위 항목으로 추가합니다
                item.SubItems.Add(reader["receiver"].ToString()); // 받는 사람 값을 하위 항목으로 추가합니다
                item.SubItems.Add(reader["address"].ToString()); // 배송 주소 값을 하위 항목으로 추가합니다
                item.SubItems.Add(reader["delivery_type"].ToString()); // 배송 종류 값을 하위 항목으로 추가합니다
                item.SubItems.Add(reader["status"].ToString()); // 배송 상태 값을 하위 항목으로 추가합니다
                item.SubItems.Add(Convert.ToDateTime(reader["send_date"]).ToString("yyyy-MM-dd")); // 발송 날짜를 문자열로 변환해 추가합니다
                lvDelivery.Items.Add(item); // 완성된 행을 ListView에 추가합니다
            }

            reader.Close(); // 데이터 리더를 닫습니다
            conn.Close(); // DB 연결을 닫습니다
        }

        void lvDelivery_SelectedIndexChanged(object sender, EventArgs e) // ListView 항목 선택 시 입력칸에 값을 채웁니다
        {
            int selectedCount = lvDelivery.SelectedItems.Count; // 현재 선택된 항목 수를 가져옵니다

            if (selectedCount == 0) // 선택된 항목이 없는 경우입니다
            {
                return; // 아무 작업 없이 메서드를 종료합니다
            }

            ListViewItem selectedItem = lvDelivery.SelectedItems[0]; // 선택된 첫 번째 행을 가져옵니다
            txtSender.Text = selectedItem.SubItems[1].Text; // 선택한 행의 보내는 사람 값을 입력칸에 넣습니다
            txtReceiver.Text = selectedItem.SubItems[2].Text; // 선택한 행의 받는 사람 값을 입력칸에 넣습니다
            txtAddress.Text = selectedItem.SubItems[3].Text; // 선택한 행의 배송 주소 값을 입력칸에 넣습니다
            cboDeliveryType.Text = selectedItem.SubItems[4].Text; // 선택한 행의 배송 종류 값을 콤보박스에 반영합니다
            cboStatus.Text = selectedItem.SubItems[5].Text; // 선택한 행의 배송 상태 값을 콤보박스에 반영합니다
            dtpSendDate.Value = DateTime.Parse(selectedItem.SubItems[6].Text); // 선택한 행의 발송 날짜 값을 날짜선택기에 반영합니다
        }

        void btnUpdate_Click(object sender, EventArgs e) // 수정 버튼 클릭 시 선택한 택배 정보를 수정합니다
        {
            int selectedCount = lvDelivery.SelectedItems.Count; // 선택된 항목 수를 확인합니다

            if (selectedCount == 0) // 선택된 항목이 없는 경우입니다
            {
                MessageBox.Show("수정할 택배 항목을 먼저 선택하세요."); // 선택 안내 메시지를 출력합니다
                return; // 수정을 중단하고 메서드를 종료합니다
            }

            int checkResult = CheckRequiredInputs(); // 보내는 사람과 받는 사람 입력 여부를 확인합니다

            if (checkResult == 1) // 필수 입력값이 비어 있는 경우입니다
            {
                MessageBox.Show("보내는 사람과 받는 사람을 모두 입력하세요."); // 입력 안내 메시지를 출력합니다
                return; // 수정을 중단하고 메서드를 종료합니다
            }

            string targetId = lvDelivery.SelectedItems[0].Text; // 수정할 대상 레코드의 id 값을 가져옵니다

            MySqlConnection conn = new MySqlConnection(connStr); // DB 연결 객체를 생성합니다
            conn.Open(); // MySQL 연결을 엽니다

            string sql = "UPDATE Delivery SET sender=@sender, receiver=@receiver, address=@address, delivery_type=@delivery_type, status=@status, send_date=@send_date WHERE id=@id"; // 선택한 id의 데이터를 수정하는 UPDATE 쿼리입니다
            MySqlCommand cmd = new MySqlCommand(sql, conn); // SQL 명령 객체를 생성합니다
            cmd.Parameters.AddWithValue("@sender", txtSender.Text.Trim()); // 수정할 보내는 사람 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@receiver", txtReceiver.Text.Trim()); // 수정할 받는 사람 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim()); // 수정할 배송 주소 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@delivery_type", cboDeliveryType.Text); // 수정할 배송 종류 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@status", cboStatus.Text); // 수정할 배송 상태 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@send_date", dtpSendDate.Value.ToString("yyyy-MM-dd")); // 수정할 발송 날짜 값을 바인딩합니다
            cmd.Parameters.AddWithValue("@id", targetId); // 수정 대상 id 값을 바인딩합니다

            cmd.ExecuteNonQuery(); // UPDATE 쿼리를 실행해 DB에 반영합니다
            conn.Close(); // DB 연결을 닫습니다

            MessageBox.Show("택배 정보가 수정되었습니다."); // 수정 완료 메시지를 출력합니다
            ClearInputs(); // 입력칸을 초기화합니다
            LoadDeliveryList(); // 수정된 내용을 반영해 목록을 새로 불러옵니다
        }

        void btnDelete_Click(object sender, EventArgs e) // 삭제 버튼 클릭 시 선택한 택배 정보를 삭제합니다
        {
            int selectedCount = lvDelivery.SelectedItems.Count; // 선택된 항목 수를 확인합니다

            if (selectedCount == 0) // 선택된 항목이 없는 경우입니다
            {
                MessageBox.Show("삭제할 택배 항목을 먼저 선택하세요."); // 선택 안내 메시지를 출력합니다
                return; // 삭제를 중단하고 메서드를 종료합니다
            }

            string targetId = lvDelivery.SelectedItems[0].Text; // 삭제할 대상 레코드의 id 값을 가져옵니다

            MySqlConnection conn = new MySqlConnection(connStr); // DB 연결 객체를 생성합니다
            conn.Open(); // MySQL 연결을 엽니다

            string sql = "DELETE FROM Delivery WHERE id=@id"; // 선택한 id의 데이터를 삭제하는 DELETE 쿼리입니다
            MySqlCommand cmd = new MySqlCommand(sql, conn); // SQL 명령 객체를 생성합니다
            cmd.Parameters.AddWithValue("@id", targetId); // 삭제 대상 id 값을 바인딩합니다

            cmd.ExecuteNonQuery(); // DELETE 쿼리를 실행해 DB에서 삭제합니다
            conn.Close(); // DB 연결을 닫습니다

            MessageBox.Show("택배 정보가 삭제되었습니다."); // 삭제 완료 메시지를 출력합니다
            ClearInputs(); // 입력칸을 초기화합니다
            LoadDeliveryList(); // 삭제 후 남은 목록을 새로 불러옵니다
        }
    }
}