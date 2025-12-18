
using System.Windows.Forms;

namespace SPMS
{
    public class ExitForm:Form
    {
        public ExitForm()
        {
            Text="Vehicle Exit";
            Width=360; Height=220;

            var l=new Label(){Text="Vehicle Number",Top=20,Left=20};
            var t=new TextBox(){
                Top=42,Left=20,Width=300,Height=26,
                BorderStyle=BorderStyle.FixedSingle,AutoSize=false};

            var b=new Button(){Text="Exit Vehicle",Top=100,Left=20,Width=300};

            b.Click+=(s,e)=>{
                var a=ParkingManager.Exit(t.Text);
                MessageBox.Show("Amount: Rs "+a);
                Close();
            };

            Controls.AddRange(new Control[]{l,t,b});
        }
    }
}
