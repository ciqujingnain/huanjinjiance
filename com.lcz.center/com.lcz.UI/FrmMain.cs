using com.lcz.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace com.lcz.UI
{
    public partial class FrmMain : FormBase
    {
        public FrmMain()
        {
            InitializeComponent();
            space.Text = "用户名：" + AppSession.UserName;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }

        private void buttonall_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            display.Text = "这里以后放【" + btn.Text + "】页面";
        }

       
    }
}
