using com.lcz.Common;
using com.lcz.DAL;
using com.lcz.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace com.lcz.UI
{
    public partial class FrmLog : FormBase
    {
        public FrmLog()
        {
            InitializeComponent();
            IDinput.PlaceholderText = "请输入账号";
            PasswordInput.PlaceholderText = "请输入密码";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string idinput = IDinput.Text;
            string passwordinput = PasswordInput.Text;
            idinput = idinput.Replace(" ", "");
            passwordinput = passwordinput.Replace(" ", "");//去空格
            UserInfo? user = UserDal.Login(idinput, passwordinput);
            if (user == null)//以后接数据库
            {
                Errortext.Text = "账号或密码错误";
                return;
            }
            else
            {
                AppSession.SetUser(user.UserName, user.Role);
                AppLogger.Information("用户{ID}登录，状态为{role}", idinput, user.Role);//记得role角色改一下
                DialogResult = DialogResult.OK;
            }
        }

        
    }
}
