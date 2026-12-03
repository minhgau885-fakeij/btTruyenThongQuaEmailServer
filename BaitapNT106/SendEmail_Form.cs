using System.IO;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;
namespace BaitapNT106
{
    public partial class SendEmail_Form : Form
    {
        public SendEmail_Form()
        {
            InitializeComponent();
        }



        private void bttBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Title = "Chọn tệp đính kèm";
            if (op.ShowDialog() == DialogResult.OK)
            {
                txtURL.Text = op.FileName;
            }
        }


        private void bttClear_Click(object sender, EventArgs e)
        {
            txtTo.Clear();
            txtSub.Clear();
            rtxContent.Clear();
            txtURL.Clear();
            lbbStatus.Text = "Sẵn sàng";
        }

        private async void bttSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFrom.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtTo.Text) ||
                    string.IsNullOrWhiteSpace(txtSub.Text) ||
                    string.IsNullOrWhiteSpace(rtxContent.Text) ||
                    string.IsNullOrWhiteSpace(txtURL.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                    return;
                }
                if (!File.Exists(txtURL.Text))
                {
                    MessageBox.Show("Vui lòng chèn tập tin đính kèm");
                    return;
                }
                bttSend.Enabled = false;
                lbbStatus.Text = "Đang gửi email ....";

                var mail = new MimeMessage();
                mail.From.Add(MailboxAddress.Parse(txtFrom.Text.Trim()));
                mail.To.Add(MailboxAddress.Parse(txtTo.Text.Trim()));
                mail.Subject = txtSub.Text;

                var builder = new BodyBuilder();
                builder.TextBody = rtxContent.Text;
                builder.Attachments.Add(txtURL.Text);
                mail.Body = builder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(txtFrom.Text.Trim(), txtPassword.Text.Replace(" ", ""));
                    await client.SendAsync(mail);
                    await client.DisconnectAsync(true);
                }
                lbbStatus.Text = "Gửi email thành công!";
                MessageBox.Show("Đã gửi email thành công!");
            }
            catch (Exception ex)
            {
                lbbStatus.Text = "Gửi email thất bại .";
                MessageBox.Show(ex.Message);
            }
            finally
            {
                bttSend.Enabled = true;
            }
        }
    }
}
