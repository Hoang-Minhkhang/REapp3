using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace REapp3
{

	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}
		public class User
		{
			public string Username;
			public string Password;
			public string Nickname;
		}
		string currentUsername = "";
		string nickname = "";
		string cuser = "";
		bool dangnhap = false;
		private void button7_Click(object sender, EventArgs e)
		{
			tabControl3.SelectedIndex = 0;
		}
		private List<User> LoadUsers()
		{
			List<User> users = new List<User>();

			string[] lines =
				System.IO.File.ReadAllLines("users.txt");

			foreach (string line in lines)
			{
				string[] p = line.Split('|');

				if (p.Length >= 3)
				{
					users.Add(new User()
					{
						Username = p[0],
						Password = p[1],
						Nickname = p[2]
					});
				}
			}
			return users;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			tabControl3.SelectedIndex = 1;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			string username = TaiKhoan.Text;
			string password = MatKhau.Text;
			string TruyenForm2 = "";
			var credentials = new Dictionary<string, string>
			{
				{ "MinhKhang1995", "123456987@admin" },
				{ "Administrator", "123456987@admin" },
				{ "Test", "test@123" },
				{ "TurboLines", "TurboLines@123" },
				{ "User1005", "123456987" }
				// DO NOT SHARE ANY INFORMATION IN THIS CHECK thank you ! 
			};

			if (credentials.TryGetValue(username, out var expected) && expected == password)
			{
				currentUsername = username;
				cuser = username;

				var nicknames = new Dictionary<string, string>
				{
					{ "MinhKhang1995", "MinhKhang" },
					{ "Administrator", "Quản trị viên" },
					{ "Test", "Người dùng thử" },
					{ "TurboLines", "TurboLines" },
					{ "User1005", "DKhang" }
					// DO NOT SHARE PRIVATE INFORMATION .
				};
				string nickname;
				if (!nicknames.TryGetValue(username, out nickname))
					nickname = username;

				// open forms with both username and nickname
				MainForm mainForm = new MainForm(username, nickname);
				mainForm.Show();
				MatKhau.Text = "";
				Form2 form2 = new Form2(username, nickname, TruyenForm2);
				form2.Show();


			}
			else
			{
				dangnhap = false;
				MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng. Vui lòng thử lại.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			this.KeyPreview = true;
		}

		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				button3.PerformClick();
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Process.Start("osk.exe");
			// thư viện system.Diagnostics
		}

		private void đăngNhậpToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			button3.PerformClick();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void button8_Click(object sender, EventArgs e)
		{
			tabControl3.SelectedIndex = 0;
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{

		}

		private void button9_Click(object sender, EventArgs e)
		{
			List<User> users = LoadUsers();
			string TruyenForm2 = "DATABASE LOG IN - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n "; 
			foreach (User user in users)
			{
				if (user.Username == TaiKhoan.Text &&
				   user.Password == MatKhau.Text)
				{
					MainForm mainform = new MainForm(user.Username , user.Nickname);
					mainform.Show();
					Form2 form2 = new Form2(user.Username, user.Nickname, TruyenForm2);
					form2.Show();

					return;
				}
			}

			MessageBox.Show("Sai tài khoản hoặc mật khẩu");
		}
	}
}
