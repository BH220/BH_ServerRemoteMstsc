using IWshRuntimeLibrary;
using Microsoft.Win32;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using File = System.IO.File;

namespace BH_ServerRemoteMstsc
{
    public partial class frmMain : Form
    {
        string defaultRegistryPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths";
        private string RootPath
        {
            get
            {
                string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\bh_soft\\Server Remote\\";
                if (Directory.Exists(path) == false) Directory.CreateDirectory(path);
                return path;
            }
        }

        private string ShortCutPath
        {
            get
            {
                string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\bh_soft\\Server Remote\\shortcut\\";
                if (Directory.Exists(path) == false) Directory.CreateDirectory(path);
                return path;
            }
        }

        private string JsonPath
        {
            get
            {
                string path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\bh_soft\\Server Remote\\";
                if (Directory.Exists(path) == false) Directory.CreateDirectory(path);
                return RootPath + "data.json";
            }
        }

        BindingList<ServerModel> Servers = new BindingList<ServerModel>();
        BindingSource bs = new BindingSource();

        public frmMain()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadData();
        }


        private void LoadData()
        {
            if (File.Exists(JsonPath))
            {
                string str = File.ReadAllText(JsonPath);
                Servers = JsonSerializer.Deserialize<BindingList<ServerModel>>(str);
            }
            grid.DataSource = Servers;
        }

        private void SaveData()
        {
            grid.DataSource = null;
            grid.DataSource = Servers;
            grid.Refresh();
            string str = JsonSerializer.Serialize(Servers);
            if (File.Exists(JsonPath)) File.Delete(JsonPath);
            File.WriteAllText(JsonPath, str);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg = IsPass();
            if (string.IsNullOrEmpty(msg) == false)
            {
                MessageBox.Show(msg);
                return;
            }
            ServerModel sm = Servers.FirstOrDefault(x => x.ServerName.ToLower() == txtName.Text.Trim().ToLower());
            if (sm != null)
            {
                if (MessageBox.Show("서버 이름 기준으로 기존 정보를 덮어씁니다.\r\n계속 하시겠습니까?", "업데이트 확인", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                    != DialogResult.Yes)
                    return;
                sm.IPAddress = txtAddress.Text;
                sm.Port = txtPort.Text;
                sm.Width = txtWidth.Text;
                sm.Heigth = txtHeight.Text;
            }
            else
            {
                sm = new ServerModel();
                sm.ServerName = txtName.Text;
                sm.IPAddress = txtAddress.Text;
                sm.Port = txtPort.Text;
                sm.Width = txtWidth.Text;
                sm.Heigth = txtHeight.Text;
                Servers.Add(sm);
            }
            SaveData();
            MakeShortCut(sm);
            Clear();
        }

        private void MakeShortCut(ServerModel sm)
        {
            string add = sm.IPAddress;
            if (string.IsNullOrEmpty(sm.Port) == false)
                add += $":{sm.Port}";
            string rdp = @$"screen mode id:i:1
use multimon:i:0
desktopwidth:i:{sm.Width}
desktopheight:i:{sm.Heigth}
session bpp:i:32
winposstr:s:0,1,-129,366,3711,2454
compression:i:1
keyboardhook:i:1
audiocapturemode:i:0
videoplaybackmode:i:1
connection type:i:7
networkautodetect:i:1
bandwidthautodetect:i:1
displayconnectionbar:i:1
enableworkspacereconnect:i:0
remoteappmousemoveinject:i:1
disable wallpaper:i:0
allow font smoothing:i:0
allow desktop composition:i:0
disable full window drag:i:1
disable menu anims:i:1
disable themes:i:0
disable cursor setting:i:0
bitmapcachepersistenable:i:1
full address:s:{add}
audiomode:i:0
redirectprinters:i:1
redirectlocation:i:0
redirectcomports:i:0
redirectsmartcards:i:1
redirectwebauthn:i:1
redirectclipboard:i:1
redirectposdevices:i:0
autoreconnection enabled:i:1
authentication level:i:2
prompt for credentials:i:0
negotiate security layer:i:1
remoteapplicationmode:i:0
alternate shell:s:
shell working directory:s:
gatewayhostname:s:
gatewayusagemethod:i:4
gatewaycredentialssource:i:4
gatewayprofileusagemethod:i:0
promptcredentialonce:i:0
gatewaybrokeringtype:i:0
use redirection server name:i:0
rdgiskdcproxy:i:0
kdcproxyname:s:
enablerdsaadauth:i:0
drivestoredirect:s:";
            string rdpExe = $"{RootPath}{sm.ServerName}.rdp";
            File.WriteAllText(rdpExe, rdp);
            MakeSC(ShortCutPath, rdpExe, sm.ServerName);
        }

        private void RemoveShortCut(ServerModel sm)
        {
            Servers.Remove(sm);
            File.Delete($"{RootPath}{sm.ServerName}.rdp");
            SaveData();
        }


        private string IsPass()
        {
            string msg = "";
            if (txtName.Text.Trim() == "")
            {
                msg += "Server Name is required.\n";
            }
            if (txtAddress.Text.Trim() == "")
            {
                msg += "IP Address is required.\n";
            }
            if (txtPort.Text.Trim() == "")
            {
                
            }
            else
            {
                if (int.TryParse(txtPort.Text.Trim(), out int port) == false || port < 1 || port > 65535)
                {
                    msg += "Port must be a number between 1 and 65535.\n";
                }
            }
            if (txtWidth.Text.Trim() == "")
            {
                msg += "Width is required.\n";
            }
            else
            {
                if (int.TryParse(txtWidth.Text.Trim(), out int width) == false || width < 100)
                {
                    msg += "Width must be a number greater than 100.\n";
                }
            }
            if (txtHeight.Text.Trim() == "")
            {
                msg += "Height is required.\n";
            }
            else
            {
                if (int.TryParse(txtHeight.Text.Trim(), out int height) == false || height < 100)
                {
                    msg += "Height must be a number greater than 100.\n";
                }
            }
            return msg;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ServerModel sm = Servers.FirstOrDefault(x => x.ServerName.ToLower() == txtName.Text.ToLower().Trim());
            if (sm != null)
            {
                RemoveShortCut(sm);
                Clear();
            }
        }

        private void Clear()
        {
            txtName.Text = txtAddress.Text = txtPort.Text = txtWidth.Text = txtHeight.Text = string.Empty;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Alt)
            {
                switch (e.KeyCode)
                {
                    case Keys.L:
                        grid.Focus();
                        break;
                    case Keys.N:
                        txtName.Focus();
                        break;
                    case Keys.A:
                        txtAddress.Focus();
                        break;
                    case Keys.P:
                        txtPort.Focus();
                        break;
                    case Keys.W:
                        txtWidth.Focus();
                        break;
                    case Keys.H:
                        txtHeight.Focus();
                        break;
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not implemented yet.");
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 숫자와 백스페이스만 허용
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var textBox = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(textBox.Text))
                return;

            if (!int.TryParse(textBox.Text, out int value))
            {
                textBox.Text = "";
                return;
            }

            if (value < 1)
            {
                textBox.Text = "1";
            }
            else if (value > 65535)
            {
                textBox.Text = "65535";
            }

            // 커서 위치 보정
            textBox.SelectionStart = textBox.Text.Length;
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true; // ★ 이게 핵심
                int idx = grid.SelectedRows[0].Index;
                if (idx > 0)
                {
                    SetValue(idx);
                }
            }
        }

        private void SetValue(int idx)
        {
            var data = Servers[idx];
            if (data == null)
                return;
            txtName.Text = data.ServerName;
            txtAddress.Text = data.IPAddress;
            txtPort.Text = data.Port;
            txtWidth.Text = data.Width;
            txtHeight.Text = data.Heigth;
            txtName.Focus();
        }


        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (sender.Equals(txtName))
                    txtAddress.Focus();
                else if (sender.Equals(txtAddress))
                    txtPort.Focus();
                else if (sender.Equals(txtPort))
                    txtWidth.Focus();
                else if (sender.Equals(txtWidth))
                    txtHeight.Focus();
                else if (sender.Equals(txtHeight))
                    btnSave_Click(null, null);

            }
        }

        private void grid_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                SetValue(e.RowIndex);
            }
        }

        /// <summary>
        /// 바로가기 만들기
        /// </summary>
        /// <param name="shortCutPath">바로가기가 위치할 폴더 경로</param>
        /// <param name="originalPath">파로가기 대상 프로그램의 전체 경로</param>
        /// <param name="file">바로가기 이름</param>
        /// <param name="description">바로가기의 설명</param>
        /// <param name="iconPath">바로가기 아이콘 전체 경로</param>
        public void MakeSC(
            string shortCutPath,
            string originalPath,
            string file,
            string description = null,
            string iconPath = null)
        {
            if (file.Contains('.'))
                file = Path.GetFileNameWithoutExtension(file);

            var shell = new WshShell(); // ← 인터페이스 기반 생성
            IWshShortcut shortcut =
                (IWshShortcut)shell.CreateShortcut(
                    Path.Combine(shortCutPath, $"{file}.lnk"));

            shortcut.TargetPath = originalPath;
            shortcut.WorkingDirectory = Path.GetDirectoryName(originalPath);

            if (!string.IsNullOrEmpty(description))
                shortcut.Description = description;

            if (!string.IsNullOrEmpty(iconPath) && File.Exists(iconPath))
                shortcut.IconLocation = iconPath;

            shortcut.Save();
            MakeRegistry(file);
        }

        private void MakeRegistry(string lnkName)
        {
            string defaultKey = string.Format(@"{0}\{1}.exe", defaultRegistryPath, lnkName);
            if (lnkName.EndsWith(".lnk") == false) lnkName = lnkName + ".lnk";
            AddKey(RegistryHive.LocalMachine, "", defaultKey, null, string.Format("{0}\\{1}", ShortCutPath, lnkName));
            AddKey(RegistryHive.LocalMachine, "", defaultKey, "path", ShortCutPath);
        }

        public bool AddKey(RegistryHive Type, string Machine, string Key, string Name, object Value)
        {
            try
            {
                string existValue = null;
                object obj = GetKeyValue(Type, Machine, Key, Name);
                if (obj != null)
                {
                    existValue = obj.ToString();
                }
                if (existValue == null || string.Equals(existValue, (string)Value.ToString(), StringComparison.CurrentCultureIgnoreCase) != true)
                {
                    RegistryKey RegKey = null;
                    RegistryKey NewKey = null;
                    try
                    {
                        RegKey = RegistryKey.OpenRemoteBaseKey(Type, Machine);
                        NewKey = RegKey.CreateSubKey(Key);
                        NewKey.SetValue(Name, Value);
                    }
                    finally
                    {
                        NewKey.Flush();                       // Store the value 시간이 많이 걸림
                        NewKey.Close();                         // Store and close
                        RegKey.Close();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public object GetKeyValue(RegistryHive Type, string Machine, string Key, string Name)
        {
            RegistryKey RegKey = null;
            RegistryKey OpenKey = null;
            object RetObj = null;
            try
            {
                RegKey = RegistryKey.OpenRemoteBaseKey(Type, Machine);
                OpenKey = RegKey.OpenSubKey(Key, true);
                if (OpenKey != null)
                {
                    RetObj = OpenKey.GetValue(Name, null);
                }
                return RetObj;
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (OpenKey != null)
                {
                    OpenKey.Close();
                }
                if (RegKey != null)
                {
                    RegKey.Close();
                }
            }
        }
    }
}
