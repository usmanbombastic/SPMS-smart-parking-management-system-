
using System.Windows.Forms;

namespace SPMS
{
    public class EntryForm:Form
    {
        public EntryForm()
        {
            Text="Vehicle Entry";
            Width=360; Height=260;

            var l1=new Label(){Text="Vehicle Number",Top=20,Left=20};
            var t1=new TextBox(){
                Top=42,Left=20,Width=300,Height=26,
                BorderStyle=BorderStyle.FixedSingle,AutoSize=false};

            var l2=new Label(){Text="Vehicle Type",Top=78,Left=20};
            var c=new ComboBox(){
                Top=100,Left=20,Width=300,Height=26,
                DropDownStyle=ComboBoxStyle.DropDownList};

            c.Items.AddRange(new[]{"Bike","Car","Big"});
            c.SelectedIndex=0;

            var b=new Button(){Text="Add Vehicle",Top=150,Left=20,Width=300};

            b.Click+=(s,e)=>{ ParkingManager.Entry(t1.Text,c.Text); Close(); };

            Controls.AddRange(new Control[]{l1,t1,l2,c,b});
        }
    }
}
