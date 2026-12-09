using System;
using System.Net;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Tối ưu kết nối HTTPS tới Supabase: tăng số luồng tải song song và bỏ bước chờ 100-Continue
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.DefaultConnectionLimit = 24;
            ServicePointManager.Expect100Continue = false;

            // Không tự khai báo DPI-aware ở đây: app đang dùng layout pixel cố định
            // (AutoScaleMode.None trên các màn hình chính). Để Windows scale đồng nhất
            // sẽ tránh tình trạng một phần control bị phóng to còn khung thì không.

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (s, e) =>
                MessageBox.Show(e.Exception.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new LoginForm());
        }
    }
}