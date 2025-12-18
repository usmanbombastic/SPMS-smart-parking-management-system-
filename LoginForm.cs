
using System.Windows.Forms;

namespace SPMS
{
    public class LoginForm : Form
    {
        public LoginForm()
        {
            Text="SPMS Login";
            Width=300; Height=240;

            var uLbl=new Label(){Text="Username",Top=20,Left=30};
            var u=new TextBox(){
                Top=42,Left=30,Width=220,Height=26,
                BorderStyle=BorderStyle.FixedSingle,AutoSize=false};

            var pLbl=new Label(){Text="Password",Top=80,Left=30};
            var p=new TextBox(){
                Top=102,Left=30,Width=220,Height=26,
                PasswordChar='*',BorderStyle=BorderStyle.FixedSingle,AutoSize=false};

            var b=new Button(){Text="Login",Top=150,Left=30,Width=220};

            b.Click+=(s,e)=>{
                if(u.Text=="admin" && p.Text=="1234")
                { Hide(); new MainForm().ShowDialog(); Close(); }
                else MessageBox.Show("Invalid login");
            };

            Controls.AddRange(new Control[]{uLbl,u,pLbl,p,b});
        }
    }
}
