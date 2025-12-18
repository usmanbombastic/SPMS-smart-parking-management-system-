
using System.Drawing;
using System.Windows.Forms;

namespace SPMS
{
    public class MainForm:Form
    {
        Panel p;
        public MainForm()
        {
            Text="SPMS Dashboard";
            Width=520; Height=360;

            p=new Panel(){Dock=DockStyle.Fill};
            Controls.Add(p);

            var b1=new Button(){Text="Vehicle Entry",Width=220,Height=40};
            var b2=new Button(){Text="Vehicle Exit",Width=220,Height=40};
            var b3=new Button(){Text="Report",Width=220,Height=40};

            b1.Click+=(s,e)=>new EntryForm().ShowDialog();
            b2.Click+=(s,e)=>new ExitForm().ShowDialog();
            b3.Click+=(s,e)=>new ReportForm().ShowDialog();

            p.Controls.AddRange(new Control[]{b1,b2,b3});
            p.Resize+=(s,e)=>Align();
            Align();
        }

        void Align()
        {
            int cx=p.Width/2-110;
            int sy=p.Height/2-70;
            p.Controls[0].Location=new Point(cx,sy);
            p.Controls[1].Location=new Point(cx,sy+55);
            p.Controls[2].Location=new Point(cx,sy+110);
        }
    }
}
