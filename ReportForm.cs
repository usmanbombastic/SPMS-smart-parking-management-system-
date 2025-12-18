
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SPMS
{
    public class ReportForm:Form
    {
        public ReportForm()
        {
            Text="Report";
            Width=650; Height=420;

            var txt=new TextBox(){
                Multiline=true,Dock=DockStyle.Fill,
                ScrollBars=ScrollBars.Both,
                BorderStyle=BorderStyle.FixedSingle};

            var btn=new Button(){Text="Download Report",Dock=DockStyle.Bottom};

            var sb=new StringBuilder();
            foreach(var h in ParkingManager.History)
                sb.AppendLine($"{h.Vehicle} | {h.Type} | IN {h.In} | OUT {h.Out} | Rs {h.Amount}");

            txt.Text=sb.ToString();

            btn.Click+=(s,e)=>{
                var sfd=new SaveFileDialog(){Filter="Text File (*.txt)|*.txt",FileName="ParkingReport.txt"};
                if(sfd.ShowDialog()==DialogResult.OK)
                { File.WriteAllText(sfd.FileName,txt.Text); MessageBox.Show("Report saved"); }
            };

            Controls.Add(txt); Controls.Add(btn);
        }
    }
}
